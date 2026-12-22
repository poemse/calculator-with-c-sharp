using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Xunit;

namespace WindowsFormsApp1.Tests
{
    public sealed class MemoryStoreTests : IDisposable
    {
        private readonly string _dir;
        private readonly string _path;

        public MemoryStoreTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "CallCulatorTests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
            _path = Path.Combine(_dir, "memory.json");
        }

        public void Dispose()
        {
            try { if (Directory.Exists(_dir)) Directory.Delete(_dir, true); }
            catch { /* best effort */ }
        }

        private MemoryStore NewStore() => new MemoryStore(_path);

        private int TempCount() => Directory.GetFiles(_dir, "*.tmp").Length;

        // 1. Missing file -> empty list, reported as Missing (not an error).
        [Fact]
        public void Load_MissingFile_ReturnsEmptyMissing()
        {
            MemoryLoadResult r = NewStore().Load();
            Assert.Equal(MemoryLoadStatus.Missing, r.Status);
            Assert.Empty(r.Items);
            Assert.False(r.IsProblem);
        }

        // 2. Valid saved memory.
        [Fact]
        public void Load_ValidArray_ReturnsItems()
        {
            File.WriteAllText(_path, "[\"42\",\"350\"]");
            MemoryLoadResult r = NewStore().Load();
            Assert.Equal(MemoryLoadStatus.Ok, r.Status);
            Assert.Equal(new[] { "42", "350" }, r.Items.ToArray());
        }

        // 3. Valid JSON null -> Ok with empty list (valid, not corrupt).
        [Fact]
        public void Load_JsonNull_ReturnsOkEmpty()
        {
            File.WriteAllText(_path, "null");
            MemoryLoadResult r = NewStore().Load();
            Assert.Equal(MemoryLoadStatus.Ok, r.Status);
            Assert.Empty(r.Items);
            Assert.False(r.IsProblem);
        }

        // 4. Empty file -> Corrupt (NOT silently empty-ok).
        [Fact]
        public void Load_EmptyFile_ReportsCorrupt()
        {
            File.WriteAllText(_path, "");
            MemoryLoadResult r = NewStore().Load();
            Assert.Equal(MemoryLoadStatus.Corrupt, r.Status);
            Assert.True(r.IsProblem);
            Assert.Empty(r.Items);
        }

        // 5. Malformed JSON -> Corrupt.
        [Fact]
        public void Load_Malformed_ReportsCorrupt()
        {
            File.WriteAllText(_path, "{ this is not valid json ");
            MemoryLoadResult r = NewStore().Load();
            Assert.Equal(MemoryLoadStatus.Corrupt, r.Status);
            Assert.True(r.IsProblem);
        }

        // 5b. Valid JSON but not an array (an object) -> Corrupt.
        [Fact]
        public void Load_NonArrayJson_ReportsCorrupt()
        {
            File.WriteAllText(_path, "{\"a\":1}");
            MemoryLoadResult r = NewStore().Load();
            Assert.Equal(MemoryLoadStatus.Corrupt, r.Status);
            Assert.True(r.IsProblem);
        }

        // 6. Save a new file.
        [Fact]
        public void Save_NewFile_WritesContent()
        {
            NewStore().Save(new List<string> { "7", "8" });
            Assert.True(File.Exists(_path));
            MemoryLoadResult r = NewStore().Load();
            Assert.Equal(MemoryLoadStatus.Ok, r.Status);
            Assert.Equal(new[] { "7", "8" }, r.Items.ToArray());
        }

        // 7. Replace an existing valid file.
        [Fact]
        public void Save_ReplaceExisting_UpdatesContent()
        {
            File.WriteAllText(_path, "[\"old\"]");
            NewStore().Save(new List<string> { "new" });
            MemoryLoadResult r = NewStore().Load();
            Assert.Equal(new[] { "new" }, r.Items.ToArray());
            Assert.Equal(0, TempCount());
        }

        // 8. When the publish step fails, the original valid file is preserved.
        [Fact]
        public void Save_PublishFails_OriginalPreserved()
        {
            File.WriteAllText(_path, "[\"keep\"]");

            MemoryStore store = NewStore();
            store.PublishOverride = (tmp, target, exists, overwrite, json) =>
                throw new IOException("simulated publish failure");

            Assert.Throws<IOException>(() => store.Save(new List<string> { "changed" }));

            // Original file still holds the previous valid data.
            MemoryLoadResult r = NewStore().Load();
            Assert.Equal(new[] { "keep" }, r.Items.ToArray());
        }

        // 9. Temp files are cleaned up after a failure.
        [Fact]
        public void Save_PublishFails_TempCleanedUp()
        {
            File.WriteAllText(_path, "[\"keep\"]");

            MemoryStore store = NewStore();
            store.PublishOverride = (tmp, target, exists, overwrite, json) =>
                throw new IOException("simulated publish failure");

            Assert.Throws<IOException>(() => store.Save(new List<string> { "changed" }));
            Assert.Equal(0, TempCount());
        }

        // 10. A corrupt file is never silently treated as an empty, saveable memory.
        [Fact]
        public void Load_CorruptFile_IsFlagged_NotSilentlyEmpty()
        {
            File.WriteAllText(_path, "###broken###");
            MemoryLoadResult r = NewStore().Load();
            Assert.Equal(MemoryLoadStatus.Corrupt, r.Status);
            Assert.True(r.IsProblem);
            Assert.False(string.IsNullOrEmpty(r.Error));
        }
    }
}
