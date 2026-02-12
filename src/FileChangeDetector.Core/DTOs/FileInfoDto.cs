using FileChangeDetector.Core.Models;


namespace FileChangeDetector.Core.DTOs
{
    /// <summary>
    /// DTO representing a file with its metadata and change status
    /// </summary>
    public class FileInfoDto
    {
        /// <summary>
        /// Relative path from monitored directory
        /// </summary>
        public string RelativePath { get; set; } = string.Empty;

        /// <summary>
        /// SHA256 hash of file content
        /// </summary>
        public string ContentHash { get; set; } = string.Empty;

        /// <summary>
        /// Current version number
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        /// File size in bytes
        /// </summary>
        public long SizeInBytes { get; set; }

        /// <summary>
        /// Last modification timestamp (UTC)
        /// </summary>
        public DateTime LastModifiedUtc { get; set; }

        /// <summary>
        /// Type of change detected (for result display)
        /// </summary>
        public FileChangeType ChangeType { get; set; }
    }
}
