using System.Security.Cryptography;


namespace FileChangeDetector.Core.Helpers
{
    /// <summary>
    /// Helper for computing file content hashes
    /// </summary>
    public static class FileHashHelper
    {
        /// <summary>
        /// Computes SHA256 hash of file content
        /// </summary>
        /// <param name="filePath">Full path to the file</param>
        /// <returns>Hex string representation of hash</returns>
        /// <exception cref="FileNotFoundException">If file doesn't exist</exception>
        /// <exception cref="IOException">If file cannot be read</exception>
        public static string ComputeFileHash(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("File not found for hashing", filePath);

            using var stream = File.OpenRead(filePath);
            using var sha256 = SHA256.Create();

            var hashBytes = sha256.ComputeHash(stream);
            return Convert.ToHexString(hashBytes);
        }

        /// <summary>
        /// Safely computes file hash, returns null on error
        /// </summary>
        public static string? TryComputeFileHash(string filePath)
        {
            try
            {
                return ComputeFileHash(filePath);
            }
            catch
            {
                return null;
            }
        }
    }
}
