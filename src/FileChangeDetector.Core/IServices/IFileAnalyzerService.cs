using FileChangeDetector.Core.DTOs;

namespace FileChangeDetector.Core.IServices
{
    /// <summary>
    /// Service for analyzing directory changes
    /// </summary>
    public interface IFileAnalyzerService
    {
        /// <summary>
        /// Analyzes directory and detects changes since last run
        /// </summary>
        /// <param name="directoryPath">Path to directory to analyze</param>
        /// <returns>Analysis result with detected changes</returns>
        Task<ChangeDetectionResultDto> AnalyzeDirectoryAsync(string directoryPath);

        /// <summary>
        /// Validates directory path before analysis
        /// </summary>
        /// <param name="directoryPath">Path to validate</param>
        /// <param name="errorMessage">Error message if invalid</param>
        /// <returns>True if valid</returns>
        bool ValidateDirectoryPath(string directoryPath, out string errorMessage);
    }
}
