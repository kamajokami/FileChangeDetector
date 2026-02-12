


namespace FileChangeDetector.Storage.Models
{
    /// <summary>
    /// Represents file in the directory snapshot
    /// </summary>
    public class FileInfoModel
    {
        /// <summary>
        /// Relative path from monitored directory ("subfolder/document.txt", e.g.)
        /// </summary>
        public string RelativePath { get; set; } = string.Empty;

        /// <summary>
        /// SHA256 hash of file content
        /// </summary>
        public string ContentHash { get; set; } = string.Empty;

        /// <summary>
        /// Current version number (starts at 1, increments on each change)
        /// </summary>
        public int Version { get; set; } = 1;

        /// <summary>
        /// File size in bytes
        /// </summary>
        public long SizeInBytes { get; set; }

        /// <summary>
        /// Last modification timestamp (UTC)
        /// </summary>
        public DateTime LastModifiedUtc { get; set; }
    }
}
