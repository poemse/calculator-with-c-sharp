using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace WindowsFormsApp1
{
    /// <summary>
    /// Persists the saved ("note") values to a JSON file in the user's
    /// LocalApplicationData folder so they survive app restarts.
    /// </summary>
    internal static class MemoryStore
    {
        private static string FilePath
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "CallCulator");
                return Path.Combine(dir, "memory.json");
            }
        }

        public static List<string> Load()
        {
            try
            {
                string path = FilePath;
                if (File.Exists(path))
                {
                    string json = File.ReadAllText(path);
                    List<string> items = JsonSerializer.Deserialize<List<string>>(json);
                    return items ?? new List<string>();
                }
            }
            catch
            {
                // Corrupt or unreadable file -> start fresh rather than crash.
            }
            return new List<string>();
        }

        /// <summary>Throws on I/O failure so the caller can surface it honestly.</summary>
        public static void Save(List<string> items)
        {
            string path = FilePath;
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            string json = JsonSerializer.Serialize(items);
            File.WriteAllText(path, json);
        }
    }
}
