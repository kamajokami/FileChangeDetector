

namespace FileChangeDetector.Core.Helpers
{
    /// <summary>
    /// Validator for file system paths
    /// </summary>
    public static class PathValidator
    {
        /// <summary>
        /// Validates that directory path exists and is accessible
        /// </summary>
        /// <param name="directoryPath">Path to validate</param>
        /// <param name="errorMessage">Error message if validation fails</param>
        /// <returns>True if valid</returns>
        public static bool IsValidDirectory(string directoryPath, out string errorMessage)
        {
            errorMessage = string.Empty;

            // Check if path is null or empty
            if (string.IsNullOrWhiteSpace(directoryPath))
            {
                errorMessage = "Directory path cannot be empty.";
                
                return false;
            }

            // Check if path contains invalid characters
            if (directoryPath.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                errorMessage = "Directory path contains invalid characters.";
                
                return false;
            }

            // Check if directory exists
            if (!Directory.Exists(directoryPath))
            {
                errorMessage = $"Directory does not exist: {directoryPath}";
                
                return false;
            }

            // Check if read access is available
            try
            {
                // Just check: Attempt to enumerate entries to validate read access
                Directory.EnumerateFileSystemEntries(directoryPath); // intentionally throw it away
            }
            catch (UnauthorizedAccessException)
            {
                errorMessage = $"Access denied to directory: {directoryPath}";
                
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Error accessing directory: {ex.Message}";
                
                return false;
            }

            return true;
        }

        /// <summary>
        /// Normalizes directory path (removes trailing slashes, converts to full path)
        /// </summary>
        public static string NormalizePath(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath))
                return string.Empty;

            return Path.GetFullPath(directoryPath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }
    }
}
