


namespace FileChangeDetector.Core.DTOs
{
    /// <summary>
    /// Result of directory analysis containing detected changes
    /// </summary>
    public class ChangeDetectionResultDto
    {
        /// <summary>
        /// Path to the analyzed directory
        /// </summary>
        public string DirectoryPath { get; set; } = string.Empty;

        /// <summary>
        /// When the analysis was performed (UTC)
        /// </summary>
        public DateTime AnalyzedAtUtc { get; set; }

        /// <summary>
        /// True if this is the first analysis (no previous snapshot)
        /// </summary>
        public bool IsFirstRun { get; set; }

        /// <summary>
        /// List of newly added files
        /// </summary>
        public List<FileInfoDto> NewFiles { get; set; } = new();

        /// <summary>
        /// List of modified files (content changed)
        /// </summary>
        public List<FileInfoDto> ModifiedFiles { get; set; } = new();

        /// <summary>
        /// List of deleted files
        /// </summary>
        public List<FileInfoDto> DeletedFiles { get; set; } = new();

        /// <summary>
        /// List of unchanged files
        /// </summary>
        public List<FileInfoDto> UnchangedFiles { get; set; } = new();

        /// <summary>
        /// Total number of files in current snapshot
        /// </summary>
        public int TotalFilesCount => NewFiles.Count + ModifiedFiles.Count + UnchangedFiles.Count;

        /// <summary>
        /// Total number of changes detected
        /// </summary>
        public int TotalChangesCount => NewFiles.Count + ModifiedFiles.Count + DeletedFiles.Count;
    }
}
