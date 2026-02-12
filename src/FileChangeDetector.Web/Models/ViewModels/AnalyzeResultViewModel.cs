using FileChangeDetector.Core.DTOs;


namespace FileChangeDetector.Web.Models.ViewModels
{
    /// <summary>
    /// ViewModel for displaying analysis results
    /// </summary>
    public class AnalyzeResultViewModel
    {
        /// <summary>
        /// Analysis result from Core layer
        /// </summary>
        public ChangeDetectionResultDto? Result { get; set; }

        /// <summary>
        /// Error message if analysis failed
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// True if analysis was successful
        /// </summary>
        public bool IsSuccess => Result != null && string.IsNullOrEmpty(ErrorMessage);

        /// <summary>
        /// Directory path that was analyzed
        /// </summary>
        public string AnalyzedPath { get; set; } = string.Empty;
    }
}
