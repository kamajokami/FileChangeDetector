using FileChangeDetector.Core.DTOs;
using FileChangeDetector.Core.Helpers;
using FileChangeDetector.Core.IServices;
using FileChangeDetector.Core.Models;
using FileChangeDetector.Storage.Interfaces;
using FileChangeDetector.Storage.Models;


namespace FileChangeDetector.Core.Services
{
    /// <summary>
    /// Service for analyzing directory changes.
    /// Provides functionality for analyzing directory content,
    /// detecting file changes (new, modified, deleted, unchanged) and maintenance
    /// file version history between executions
    /// </summary>
    public class FileAnalyzerService : IFileAnalyzerService
    {
        /// <summary>
        /// Repository responsible for persisting and loading directory snapshots
        /// </summary>
        private readonly ISnapshotRepository _snapshotRepository;

        /// <summary>
        /// Initializes a new instance of the class
        /// </summary>
        /// <param name="snapshotRepository">Repository used for loading and saving directory snapshots</param>
        /// <exception cref="ArgumentNullException">Thrown when snapshotRepository is null</exception>
        public FileAnalyzerService(ISnapshotRepository snapshotRepository)
        {
            _snapshotRepository = snapshotRepository ?? throw new ArgumentNullException(nameof(snapshotRepository));
        }

        /// <summary>
        /// Validates whether provided directory path exists and is accessible
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <param name="errorMessage"></param>
        /// <returns></returns>
        public bool ValidateDirectoryPath(string directoryPath, out string errorMessage)
        {
            return PathValidator.IsValidDirectory(directoryPath, out errorMessage);
        }

        /// <summary>
        /// Analyzes a directory and detects file changes compared to the previous execution
        /// </summary>
        /// <param name="directoryPath"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public async Task<ChangeDetectionResultDto> AnalyzeDirectoryAsync(string directoryPath)
        {
            // Normalize path to ensure consistent comparison and storage
            directoryPath = PathValidator.NormalizePath(directoryPath);

            // Validate directory
            if (!ValidateDirectoryPath(directoryPath, out var errorMessage))
            {
                throw new ArgumentException(errorMessage, nameof(directoryPath));
            }

            // Create current snapshot
            var currentSnapshot = CreateCurrentSnapshot(directoryPath);

            // Load previous snapshot (if exists)
            var previousSnapshot = await _snapshotRepository.LoadSnapshotAsync(directoryPath);

            // Compare snapshots
            var result = CompareSnapshots(currentSnapshot, previousSnapshot);

            // Save current snapshot for next execution
            await _snapshotRepository.SaveSnapshotAsync(currentSnapshot);

            return result;
        }

        /// <summary>
        /// Creates a snapshot of current directory state
        /// </summary>
        private DirectorySnapshot CreateCurrentSnapshot(string directoryPath)
        {
            var snapshot = new DirectorySnapshot
            {
                DirectoryPath = directoryPath,
                CreatedAtUtc = DateTime.UtcNow,
                Files = new List<FileInfoModel>()
            };

            // Get all files recursively
            var allFiles = Directory.GetFiles(directoryPath, "*.*", SearchOption.AllDirectories);

            foreach (var filePath in allFiles)
            {
                try
                {
                    var fileInfo = new FileInfo(filePath);

                    // Skip files larger than 50 MB (as per requirements)
                    if (fileInfo.Length > 50 * 1024 * 1024)
                        continue;

                    // Convert absolute path to relative path (portable and stable comparison)
                    var relativePath = Path.GetRelativePath(directoryPath, filePath);

                    // Compute SHA256 hash of file content
                    var hash = FileHashHelper.ComputeFileHash(filePath);

                    snapshot.Files.Add(new FileInfoModel
                    {
                        RelativePath = relativePath,
                        ContentHash = hash,
                        Version = 1, // Initial version - may be updated during comparison
                        SizeInBytes = fileInfo.Length,
                        LastModifiedUtc = fileInfo.LastWriteTimeUtc
                    });
                }
                catch (Exception)
                {
                    // Skip files that cannot be read / be accessed (locked, permission issues, etc.)
                    continue;
                }
            }

            return snapshot;
        }

        /// <summary>
        /// Compares current snapshot with previous and detects changes
        /// </summary>
        /// <param name="currentSnapshot">Snapshot from current execution.</param>
        /// <param name="previousSnapshot">Snapshot from previous execution (if any).</param>
        /// <returns>Detected change result.</returns>
        private ChangeDetectionResultDto CompareSnapshots(
            DirectorySnapshot currentSnapshot, DirectorySnapshot? previousSnapshot)
        {
            var result = new ChangeDetectionResultDto
            {
                DirectoryPath = currentSnapshot.DirectoryPath,
                AnalyzedAtUtc = currentSnapshot.CreatedAtUtc,
                IsFirstRun = previousSnapshot is null
            };

            // First run - all files are considered new
            if (previousSnapshot is null)
            {
                result.NewFiles = currentSnapshot.Files.Select(f => new FileInfoDto
                {
                    RelativePath = f.RelativePath,
                    ContentHash = f.ContentHash,
                    Version = 1,
                    SizeInBytes = f.SizeInBytes,
                    LastModifiedUtc = f.LastModifiedUtc,
                    ChangeType = FileChangeType.New
                }).ToList();

                return result;
            }

            // Convert file lists to dictionaries for O(1) fast lookup
            var previousFilesDict = previousSnapshot.Files.ToDictionary(f => f.RelativePath);
            var currentFilesDict = currentSnapshot.Files.ToDictionary(f => f.RelativePath);

            // Detect new, modified and unchanged files
            foreach (var currentFile in currentSnapshot.Files)
            {
                if (!previousFilesDict.TryGetValue(currentFile.RelativePath, out var previousFile))
                {
                    // New file
                    result.NewFiles.Add(new FileInfoDto
                    {
                        RelativePath = currentFile.RelativePath,
                        ContentHash = currentFile.ContentHash,
                        Version = 1,
                        SizeInBytes = currentFile.SizeInBytes,
                        LastModifiedUtc = currentFile.LastModifiedUtc,
                        ChangeType = FileChangeType.New
                    });

                    // Update version in current snapshot
                    currentFile.Version = 1;
                }
                else if (currentFile.ContentHash != previousFile.ContentHash)
                {
                    // Modified file
                    var newVersion = previousFile.Version + 1;

                    result.ModifiedFiles.Add(new FileInfoDto
                    {
                        RelativePath = currentFile.RelativePath,
                        ContentHash = currentFile.ContentHash,
                        Version = newVersion,
                        SizeInBytes = currentFile.SizeInBytes,
                        LastModifiedUtc = currentFile.LastModifiedUtc,
                        ChangeType = FileChangeType.Modified
                    });

                    // Update version in current snapshot
                    currentFile.Version = newVersion;
                }
                else
                {
                    // Unchanged file
                    result.UnchangedFiles.Add(new FileInfoDto
                    {
                        RelativePath = currentFile.RelativePath,
                        ContentHash = currentFile.ContentHash,
                        Version = previousFile.Version,
                        SizeInBytes = currentFile.SizeInBytes,
                        LastModifiedUtc = currentFile.LastModifiedUtc,
                        ChangeType = FileChangeType.Unchanged
                    });

                    // Keep previous version
                    currentFile.Version = previousFile.Version;
                }
            }

            // Detect deleted files
            foreach (var previousFile in previousSnapshot.Files)
            {
                if (!currentFilesDict.ContainsKey(previousFile.RelativePath))
                {
                    // DELETED FILE
                    result.DeletedFiles.Add(new FileInfoDto
                    {
                        RelativePath = previousFile.RelativePath,
                        ContentHash = previousFile.ContentHash,
                        Version = previousFile.Version,
                        SizeInBytes = previousFile.SizeInBytes,
                        LastModifiedUtc = previousFile.LastModifiedUtc,
                        ChangeType = FileChangeType.Deleted
                    });
                }
            }

            return result;
        }
    }
}
