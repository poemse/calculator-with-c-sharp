using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

[assembly: InternalsVisibleTo("WindowsFormsApp1.Tests")]

namespace WindowsFormsApp1
{
    /// <summary>Outcome of a memory load, so callers can distinguish "no data" from "corrupt".</summary>
    public enum MemoryLoadStatus
    {
        /// <summary>No file existed; an empty memory is the correct result.</summary>
        Missing,
        /// <summary>Loaded successfully (possibly an empty list).</summary>
        Ok,
        /// <summary>File exists but is empty/malformed/non-array JSON. The file is preserved.</summary>
        Corrupt,
        /// <summary>File exists but could not be read (access/permission/IO). The file is preserved.</summary>
        AccessError
    }

    public sealed class MemoryLoadResult
    {
        public MemoryLoadStatus Status;
        public List<string> Items = new List<string>();
        public string Error;

        public bool IsProblem => Status == MemoryLoadStatus.Corrupt || Status == MemoryLoadStatus.AccessError;
    }

    /// <summary>
    /// Persists the saved ("note") values to a JSON file. Writing is atomic
    /// (temp file + in-place replace) and loading never silently treats a
    /// corrupt file as empty, so recoverable data is never destroyed.
    /// </summary>
    internal sealed class MemoryStore
    {
        private readonly string _filePath;

        /// <summary>
        /// Test seam: when set, used instead of the real in-place replace/move.
        /// Lets tests deterministically simulate a publish failure without
        /// relying on fragile permission tricks. Not used in production.
        /// </summary>
        internal Func<string, string, bool, bool, string, bool> PublishOverride = null;

        public MemoryStore()
            : this(DefaultPath())
        {
        }

        public MemoryStore(string filePath)
        {
            _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        }

        private static string DefaultPath()
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CallCulator");
            return Path.Combine(dir, "memory.json");
        }

        public MemoryLoadResult Load()
        {
            MemoryLoadResult result = new MemoryLoadResult();

            if (!File.Exists(_filePath))
            {
                result.Status = MemoryLoadStatus.Missing;
                return result;
            }

            string json;
            try
            {
                json = File.ReadAllText(_filePath, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                result.Status = MemoryLoadStatus.AccessError;
                result.Error = ex.Message;
                return result;
            }

            if (string.IsNullOrWhiteSpace(json))
            {
                result.Status = MemoryLoadStatus.Corrupt;
                result.Error = "The memory file is empty.";
                return result;
            }

            try
            {
                List<string> items = JsonSerializer.Deserialize<List<string>>(json);
                // Valid JSON that is null or an empty array -> empty memory, not corruption.
                result.Items = items ?? new List<string>();
                result.Status = MemoryLoadStatus.Ok;
                return result;
            }
            catch (JsonException ex)
            {
                result.Status = MemoryLoadStatus.Corrupt;
                result.Error = ex.Message;
                return result;
            }
        }

        /// <summary>
        /// Atomically writes the list to the target path. Serializes fully before
        /// touching the destination, writes to a uniquely named temp file in the same
        /// directory, flushes to disk, then publishes via replace/move. On any failure
        /// the existing valid file is left intact and the temp file is cleaned up.
        /// Genuine I/O errors propagate to the caller.
        /// </summary>
        public void Save(List<string> items)
        {
            string json = JsonSerializer.Serialize(items ?? new List<string>());
            string dir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            string tmp = _filePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            bool published = false;
            try
            {
                using (FileStream fs = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(json);
                    fs.Write(bytes, 0, bytes.Length);
                    fs.Flush(flushToDisk: true);
                }

                bool exists = File.Exists(_filePath);

                if (PublishOverride != null)
                {
                    // Test seam only.
                    published = PublishOverride(tmp, _filePath, exists, true, json);
                    return;
                }

                if (exists)
                {
                    // Atomic same-volume replace; null backup => no extra backup file.
                    File.Replace(tmp, _filePath, null);
                }
                else
                {
                    File.Move(tmp, _filePath, overwrite: true);
                }
                published = true;
            }
            finally
            {
                if (!published && File.Exists(tmp))
                {
                    try { File.Delete(tmp); } catch { /* best-effort cleanup */ }
                }
            }
        }
    }
}
