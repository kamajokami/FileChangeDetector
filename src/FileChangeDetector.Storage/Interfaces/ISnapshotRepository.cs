using FileChangeDetector.Storage.Models;


namespace FileChangeDetector.Storage.Interfaces
{
    /// <summary>
    /// Repository for loading and saving directory snapshots
    /// </summary>
    public interface ISnapshotRepository
    {
        /// <summary>
        /// Saves a directory snapshot to persistent storage
        /// </summary>
        /// <param name="snapshot">Snapshot to save</param>
        Task SaveSnapshotAsync(DirectorySnapshot snapshot);

        /// <summary>
        /// Loads the latest snapshot for a given directory
        /// </summary>
        /// <param name="directoryPath">Path to the monitored directory</param>
        /// <returns>Snapshot if found, null otherwise</returns>
        Task<DirectorySnapshot?> LoadSnapshotAsync(string directoryPath);

        /// <summary>
        /// Checks if snapshot exists for the given directory
        /// </summary>
        /// <param name="directoryPath">Path to the monitored directory</param>
        /// <returns>True if snapshot exists</returns>
        Task<bool> SnapshotExistsAsync(string directoryPath);

        /// <summary>
        /// Deletes snapshot for given directory
        /// </summary>
        /// <param name="directoryPath">Path to the monitored directory</param>
        Task DeleteSnapshotAsync(string directoryPath);
    }
}
