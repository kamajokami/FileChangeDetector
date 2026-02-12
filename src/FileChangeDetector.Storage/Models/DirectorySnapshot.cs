


namespace FileChangeDetector.Storage.Models
{
    /// <summary>
    /// Represents complete snapshot of monitored directory
    /// </summary>
    public class DirectorySnapshot
    {
        /// <summary>
        /// Full path to the monitored directory
        /// </summary>
        public string DirectoryPath { get; set; } = string.Empty;

        /// <summary>
        /// When this snapshot was created (UTC)
        /// </summary>
        public DateTime CreatedAtUtc { get; set; }

        /// <summary>
        /// List of all files in the directory at snapshot time
        /// </summary>
        public List<FileInfoModel> Files { get; set; } = new();

        /// <summary>
        /// Total number of files in this snapshot
        /// </summary>
        public int TotalFiles => Files.Count;
    }
}
