

namespace FileChangeDetector.Core.Models
{
    /// <summary>
    /// Type of change detected in file
    /// </summary>
    public enum FileChangeType
    {
        /// <summary>
        /// File exists in both snapshots with identical content
        /// </summary>
        Unchanged = 0,

        /// <summary>
        /// File exists only in new snapshot (newly added)
        /// </summary>
        New = 1,

        /// <summary>
        /// File exists in both snapshots but content has changed
        /// </summary>
        Modified = 2,

        /// <summary>
        /// File exists only in old snapshot (deleted)
        /// </summary>
        Deleted = 3
    }
}
