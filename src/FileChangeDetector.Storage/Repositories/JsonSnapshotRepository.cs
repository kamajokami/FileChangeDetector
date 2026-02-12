using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FileChangeDetector.Storage.Interfaces;
using FileChangeDetector.Storage.Models;


namespace FileChangeDetector.Storage.Repositories
{
    /// <summary>
    /// JSON-based implementation of snapshot repository
    /// Stores snapshots in App_Data/snapshots/{hash}.json
    /// </summary>
    public class JsonSnapshotRepository : ISnapshotRepository
    {
        private readonly string _storageBasePath;
        private readonly JsonSerializerOptions _jsonOptions;

        public JsonSnapshotRepository()
        {
            // Storage path: ~/App_Data/snapshots/
            _storageBasePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "App_Data",
                "snapshots"
            );

            // Ensure directory exists
            Directory.CreateDirectory(_storageBasePath);

            // JSON serialization options
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
        }

        public async Task SaveSnapshotAsync(DirectorySnapshot snapshot)
        {
            ArgumentNullException.ThrowIfNull(snapshot);

            var filePath = GetSnapshotFilePath(snapshot.DirectoryPath);
            var json = JsonSerializer.Serialize(snapshot, _jsonOptions);

            await File.WriteAllTextAsync(filePath, json);
        }

        public async Task<DirectorySnapshot?> LoadSnapshotAsync(string directoryPath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directoryPath);

            var filePath = GetSnapshotFilePath(directoryPath);

            if (!File.Exists(filePath))
                return null;

            var json = await File.ReadAllTextAsync(filePath);
            
            return JsonSerializer.Deserialize<DirectorySnapshot>(json, _jsonOptions);
        }

        public Task<bool> SnapshotExistsAsync(string directoryPath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directoryPath);

            var filePath = GetSnapshotFilePath(directoryPath);
            
            return Task.FromResult(File.Exists(filePath));
        }

        public Task DeleteSnapshotAsync(string directoryPath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directoryPath);

            var filePath = GetSnapshotFilePath(directoryPath);

            if (File.Exists(filePath))
                File.Delete(filePath);

            return Task.CompletedTask;
        }

        /// <summary>
        /// Generates unique filename based on directory path hash
        /// Example: C:\TestDir -> snapshot_A1B2C3D4.json
        /// </summary>
        private string GetSnapshotFilePath(string directoryPath)
        {
            var hash = ComputePathHash(directoryPath);
            var fileName = $"snapshot_{hash}.json";
           
            return Path.Combine(_storageBasePath, fileName);
        }

        /// <summary>
        /// Computes SHA256 hash of directory path for unique identification
        /// </summary>
        private static string ComputePathHash(string path)
        {
            var normalizedPath = Path.GetFullPath(path).ToLowerInvariant();
            var bytes = Encoding.UTF8.GetBytes(normalizedPath);
            var hashBytes = SHA256.HashData(bytes);

            // Return first 8 characters of hex hash
            return Convert.ToHexString(hashBytes)[..8];
        }
    }
}
