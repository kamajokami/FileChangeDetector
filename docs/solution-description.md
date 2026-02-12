# File Change Detector - Technical Solution Description

### Original Assignment

**EXERCISE TASK**

A simple program that can detect changes in a local directory given as input.

---

## Solution Overview

# Architecture Decision: Three-Layer Architecture

The application follows a **clean three-layer architecture** to ensure:
- **Separation of Concerns** - Each layer has a single responsibility
- **Testability** - Layers can be tested independently
- **Maintainability** - Easy to modify and extend
- **Scalability** - Can add features without major refactoring
```
┌─────────────────────────────────────┐
│   FileChangeDetector.Web (MVC)      │ ← Presentation Layer
│   - Controllers                     │
│   - Views (Razor)                   │
│   - ViewModels                      │
└──────────────┬──────────────────────┘
               │
               ↓
┌─────────────────────────────────────┐
│   FileChangeDetector.Core           │ ← Business Logic Layer
│   - Services (IFileAnalyzerService) │
│   - DTOs                            │
│   - Helpers (Hash, Validation)      │
└──────────────┬──────────────────────┘
               │
               ↓
┌─────────────────────────────────────┐
│   FileChangeDetector.Storage        │ ← Data Access Layer
│   - Repositories (JSON)             │
│   - Models                          │
│   - Interfaces                      │
└─────────────────────────────────────┘
```

---

## Core Components

### 1. FileAnalyzerService (Business Logic)

**Location:** `FileChangeDetector.Core/Services/FileAnalyzerService.cs`

**Responsibilities:**
- Validate directory paths
- Create snapshots of current directory state
- Compare current snapshot with previous snapshot
- Detect changes (New / Modified / Deleted / Unchanged)
- Update file versions

**Key Algorithm:**
csharp
public async Task<ChangeDetectionResultDto> AnalyzeDirectoryAsync(string directoryPath)
{
    // 1. Validate directory exists and is accessible
    ValidateDirectoryPath(directoryPath, out var error);
    
    // 2. Create snapshot of current state
    var currentSnapshot = CreateCurrentSnapshot(directoryPath);
    
    // 3. Load previous snapshot (if exists)
    var previousSnapshot = await _snapshotRepository.LoadSnapshotAsync(directoryPath);
    
    // 4. Compare snapshots
    var result = CompareSnapshots(currentSnapshot, previousSnapshot);
    
    // 5. Save new snapshot
    await _snapshotRepository.SaveSnapshotAsync(currentSnapshot);
    
    return result;
}


### 2. Change Detection Logic

**Hash-Based Comparison:
csharp
// Modified if hash differs
if (currentFile.ContentHash != previousFile.ContentHash)
{
    // Version increment
    currentFile.Version = previousFile.Version + 1;
    result.ModifiedFiles.Add(currentFile);
}


**Change Types:
csharp
public enum FileChangeType
{
    Unchanged = 0,  // Same hash
    New = 1,        // Not in previous snapshot
    Modified = 2,   // Different hash
    Deleted = 3     // In previous snapshot, not in current
}


### 3. Snapshot Storage (JSON)

**Location:** `FileChangeDetector.Storage/Repositories/JsonSnapshotRepository.cs`

**File Naming Strategy:
csharp
// Example: C:\TestDir → snapshot_A1B2C3D4.json
private string GetSnapshotFilePath(string directoryPath)
{
    var hash = ComputePathHash(directoryPath); // SHA256 of path
    return Path.Combine(_storageBasePath, $"snapshot_{hash}.json");
}


**Storage Location:
FileChangeDetector.Web/
└── App_Data/
    └── snapshots/
        ├── snapshot_A1B2C3D4.json  ← C:\TestDir1
        ├── snapshot_F5E6D7C8.json  ← C:\TestDir2
        └── snapshot_9B8A7C6D.json  ← /home/user/docs


### 4. Hash Computation

**Algorithm: SHA256

**Purpose:
- Reliable content change detection
- Fast comparison (hash vs. hash, not byte-by-byte)
- Industry standard for integrity verification


**Implementation:
csharp
public static string ComputeFileHash(string filePath)
{
    using var stream = File.OpenRead(filePath);
    using var sha256 = SHA256.Create();
    
    var hashBytes = sha256.ComputeHash(stream);
    return Convert.ToHexString(hashBytes);
}



**Why SHA256?
- ✅ Collision resistant (virtually impossible for two different files to have same hash)
- ✅ Fast enough for files up to 50 MB
- ✅ Standard library support (`System.Security.Cryptography`)



## User Interface

### Home Page (Landing)
- Hero section with gradient
- Feature showcase
- Technical stack overview
- Specifications display

### Analyzer Page
- **Input:** Directory path textbox
- **Action:** "Run Analysis" button
- **Validation:** Client-side and server-side
- **Error Handling:** User-friendly error messages

### Results Page
- **Summary Cards:** Count of New / Modified / Deleted / Unchanged
- **Detailed Tables:** File-by-file breakdown with:
  - Relative path
  - Version number
  - File size (formatted)
  - Last modified timestamp
- **Color Coding:**
  - Green = New
  - Yellow = Modified
  - Red = Deleted
  - Gray = Unchanged




## Configuration and Settings

### Dependency Injection

**Program.cs:
csharp
// Register Core services
builder.Services.AddCoreServices();

// Register Storage services
builder.Services.AddStorageServices();


**ServiceExtensions.cs (Core):
csharp
services.AddScoped<IFileAnalyzerService, FileAnalyzerService>();


**StorageExtensions.cs:
csharp
services.AddSingleton<ISnapshotRepository, JsonSnapshotRepository>();


### Application Settings

**appsettings.json:
json
{
  "ApplicationSettings": {
    "MaxFileSizeMB": 50,
    "MaxFilesPerDirectory": 100,
    "SnapshotStoragePath": "App_Data/snapshots"
  }
}




## Error Handling

### Validation Errors
- **Empty Path:** "Directory path cannot be empty."
- **Invalid Characters:** "Directory path contains invalid characters."
- **Non-Existent Directory:** "Directory does not exist: {path}"
- **Access Denied:** "Access denied to directory: {path}"

### Runtime Errors
- **File Locked:** Skipped silently (no error thrown)
- **Permission Issues:** Caught and displayed to user
- **Large Files:** Automatically skipped (>50 MB)

### Logging
- Uses built-in ILogger<T>`
- Logs:
  - Analysis start/completion
  - Detected changes count
  - Warnings (access denied, etc.)
  - Errors (unexpected exceptions)





## Security Considerations

### Path Validation
csharp
// Prevents path traversal attacks
var normalizedPath = Path.GetFullPath(directoryPath);

// Checks for invalid characters
if (directoryPath.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
    throw new ArgumentException("Invalid path");


### File Access
- **Read-Only:** Application only reads files, never modifies them
- **Permission Check:** Validates read access before processing
- **Error Handling:** Gracefully handles permission errors

### Input Sanitization
- Uses ASP.NET Core built-in validation
- AntiForgeryToken on POST requests
- No SQL injection risk (no database)
- No XSS risk (all output is HTML-encoded by Razor)





## Performance Characteristics

### Time Complexity

| Operation | Complexity | Notes |
|-----------|-----------|-------|
| Directory Scan | O(n) | n = number of files |
| Hash Computation | O(m) | m = file size |
| Snapshot Comparison | O(n) | Using Dictionary lookup |
| JSON Serialization | O(n) | n = number of files |

### Space Complexity

| Component | Size | Notes |
|-----------|------|-------|
| Snapshot JSON | ~200 bytes/file | Depends on path length |
| In-Memory Snapshot | ~500 bytes/file | During analysis |
| Hash String | 64 bytes | SHA256 hex string |



## Testing 

### 1: First Run

Input: C:\TestDir (contains 5 files)
Expected Output:
  - New Files: 5 (all v1)
  - Modified Files: 0
  - Deleted Files: 0
  - Unchanged Files: 0


### 2: No Changes

Input: C:\TestDir (run twice without changes)
Expected Output:
  - New Files: 0
  - Modified Files: 0
  - Deleted Files: 0
  - Unchanged Files: 5


### 3: File Modified

Input: C:\TestDir
Action: Edit file.txt content
Expected Output:
  - New Files: 0
  - Modified Files: 1 (file.txt v2)
  - Deleted Files: 0
  - Unchanged Files: 4


### 4: File Renamed

Input: C:\TestDir
Action: Rename file.txt → renamed.txt
Expected Output:
  - New Files: 1 (renamed.txt v1)
  - Modified Files: 0
  - Deleted Files: 1 (file.txt)
  - Unchanged Files: 4




## Limitations & Future Improvements

### Current Limitations

1. **No Rename Detection**
   - Renaming is detected as Delete + New
   - **Solution:** Track file content hash across renames

2. **Sequential Processing**
   - Large directories may be slow
   - **Solution:** Implement parallel file hashing

3. **Single User**
   - Not designed for concurrent access
   - **Solution:** Add file locking or database backend

4. **No Snapshot History**
   - Only keeps latest snapshot
   - **Solution:** Archive old snapshots with timestamps

5. **Manual Execution**
   - No background monitoring
   - **Solution:** Add FileSystemWatcher for real-time detection




**Author:** Candidate for PUXDesign Web Developer Position