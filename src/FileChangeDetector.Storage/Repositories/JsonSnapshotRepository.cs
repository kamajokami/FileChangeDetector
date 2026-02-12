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
        /// <summary>
        /// Base directory where all snapshot JSON files are stored - root folder
        /// </summary>
        private readonly string _storageBasePath;

        /// <summary>
        /// JSON serialization settings used for saving and loading snapshots
        /// </summary>
        private readonly JsonSerializerOptions _jsonOptions;

        /// <summary>
        /// Initializes new instance of JsonSnapshotRepository
        /// Responsibilities:
        /// Defines physical storage location
        /// Ensures snapshot directory exists
        /// Configures JSON serialization options
        /// </summary>
        public JsonSnapshotRepository()
        {
            // Storage path: ~/App_Data/snapshots/
            _storageBasePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "App_Data",
                "snapshots"
            );

            // Ensure directory exists - If it does not exist - create automatically
            Directory.CreateDirectory(_storageBasePath);

            // JSON serialization behavior
            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true, // human-readable for debugging
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase // Converts property names to camelCase
            };
        }

        /// <summary>
        /// Saves a directory snapshot to disk
        /// </summary>
        /// <param name="snapshot">Snapshot to persist</param>
        /// <returns></returns>
        public async Task SaveSnapshotAsync(DirectorySnapshot snapshot)
        {
            // Validate input argument
            ArgumentNullException.ThrowIfNull(snapshot);

            // Generate full file path based on directory hash
            var filePath = GetSnapshotFilePath(snapshot.DirectoryPath);

            // Serialize snapsho
            var json = JsonSerializer.Serialize(snapshot, _jsonOptions);

            // Write JSON content to disk
            await File.WriteAllTextAsync(filePath, json);
        }

        /// <summary>
        /// Loads a previously stored snapshot for the specified directory
        /// </summary>
        /// <param name="directoryPath">Deserialized or null</param>
        /// <returns>Returns null if no snapshot exists</returns>
        public async Task<DirectorySnapshot?> LoadSnapshotAsync(string directoryPath)
        {
            // Validate input
            ArgumentException.ThrowIfNullOrWhiteSpace(directoryPath);

            // Resolve snapshot file path
            var filePath = GetSnapshotFilePath(directoryPath);

            if (!File.Exists(filePath))
                return null;

            // Read JSON content from disk
            var json = await File.ReadAllTextAsync(filePath);

            // Deserialize JSON into DirectorySnapshot object
            return JsonSerializer.Deserialize<DirectorySnapshot>(json, _jsonOptions);
        }

        /// <summary>
        /// Checks whether snapshot exists for specified directory
        /// </summary>
        /// <param name="directoryPath">Directory path to check</param>
        /// <returns>True if snapshot file exists, otherwise false</returns>
        public Task<bool> SnapshotExistsAsync(string directoryPath)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(directoryPath);

            var filePath = GetSnapshotFilePath(directoryPath);

            // Return existence check wrapped in completed Task
            return Task.FromResult(File.Exists(filePath));
        }

        /// <summary>
        /// Deletes an existing snapshot file for the specified directory
        /// </summary>
        /// <param name="directoryPath">Directory path whose snapshot should be deleted</param>
        /// <returns>A completed task</returns>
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

            // Build filename using hash
            var fileName = $"snapshot_{hash}.json";
           
            return Path.Combine(_storageBasePath, fileName);
        }

        /// <summary>
        /// Computes SHA256 hash of directory path for unique identification
        /// Steps:
        /// 1. Normalize to absolute path
        /// 2. Convert to lowercase (case-insensitive environments)
        /// 3. Convert to UTF8 bytes
        /// 4. Compute SHA256 hash
        /// 5. Return first 8 hex characters for compact filename usage
        /// </summary>
        /// <param name="path">Directory path.</param>
        /// <returns>First 8 characters of SHA256 hex hash</returns>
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
