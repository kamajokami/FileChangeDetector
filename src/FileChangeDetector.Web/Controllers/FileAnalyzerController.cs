using FileChangeDetector.Core.IServices;
using FileChangeDetector.Web.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;


namespace FileChangeDetector.Web.Controllers
{
    /// <summary>
    /// Controller for file change detection and analysis
    /// </summary>
    public class FileAnalyzerController : Controller
    {
        private readonly IFileAnalyzerService _fileAnalyzerService;
        private readonly ILogger<FileAnalyzerController> _logger;


        public FileAnalyzerController(IFileAnalyzerService fileAnalyzerService, ILogger<FileAnalyzerController> logger)
        {
            _fileAnalyzerService = fileAnalyzerService;
            _logger = logger;
        }


        /// <summary>
        /// GET: Display analysis form
        /// </summary>
        [HttpGet]
        public IActionResult Index()
        {
            return View(new AnalyzeRequestViewModel());
        }

        /// <summary>
        /// POST: Analyze directory and show results
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Analyze(AnalyzeRequestViewModel model)
        {
            var resultViewModel = new AnalyzeResultViewModel
            {
                AnalyzedPath = model.DirectoryPath
            };

            if (!ModelState.IsValid)
            {
                resultViewModel.ErrorMessage = "Please provide a valid directory path.";
                
                return View("Index", model);
            }

            try
            {
                // Validate directory path
                if (!_fileAnalyzerService.ValidateDirectoryPath(model.DirectoryPath, out var validationError))
                {
                    resultViewModel.ErrorMessage = validationError;
                    
                    ModelState.AddModelError(nameof(model.DirectoryPath), validationError);
                    
                    return View("Index", model);
                }

                // Perform analysis
                _logger.LogInformation("Starting analysis for directory: {Path}", model.DirectoryPath);
                
                var result = await _fileAnalyzerService.AnalyzeDirectoryAsync(model.DirectoryPath);

                resultViewModel.Result = result;
                
                _logger.LogInformation("Analysis completed. Changes detected: {Count}", result.TotalChangesCount);

                return View("Result", resultViewModel);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Access denied to directory: {Path}", model.DirectoryPath);
                
                resultViewModel.ErrorMessage = $"Access denied: {ex.Message}";
                
                ModelState.AddModelError(string.Empty, resultViewModel.ErrorMessage);
                
                return View("Index", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error analyzing directory: {Path}", model.DirectoryPath);
                
                resultViewModel.ErrorMessage = $"An error occurred: {ex.Message}";
               
                ModelState.AddModelError(string.Empty, resultViewModel.ErrorMessage);
                
                return View("Index", model);
            }
        }

        /// <summary>
        /// GET: Clear form and return to index
        /// </summary>
        [HttpGet]
        public IActionResult Clear()
        {
            return RedirectToAction(nameof(Index));
        }
    }
}
