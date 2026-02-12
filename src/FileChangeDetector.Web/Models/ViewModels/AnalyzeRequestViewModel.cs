using System.ComponentModel.DataAnnotations;


namespace FileChangeDetector.Web.Models.ViewModels
{
    /// <summary>
    /// ViewModel for directory analysis request
    /// </summary>
    public class AnalyzeRequestViewModel
    {
        /// <summary>
        /// Path to directory to analyze
        /// </summary>
        [Required(ErrorMessage = "Directory path is required.")]
        [Display(Name = "Directory Path")]
        public string DirectoryPath { get; set; } = string.Empty;
    }
}
