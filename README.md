### File Change Detector

### Overview

**File Change Detector** 
is an ASP.NET Core MVC application designed to monitor local directories and detect file changes. 
The application tracks new, modified, and deleted files by comparing content hashes (SHA256) and 
maintains automatic version control for each file.

## Key Features

- Change Detection - Identifies new, modified, and deleted files
- Automatic Versioning - Tracks file versions (v1, v2, v3...)
- Hash-Based Comparison - Uses SHA256 for reliable content change detection
- JSON Persistence - Lightweight snapshot storage without database dependency
- Clean Architecture - Three-layer design (Web / Core / Storage)
- Responsive UI - Built with Bootstrap 5



### Quick Start

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 or VS Code (optional)
- Windows / Linux / macOS


### Installation

** 1. Clone repository
bash
git clone https://github.com/kamajokami/FileChangeDetector
cd FileChangeDetector

** 2. Restore dependencies
bash
dotnet restore


** 3. Build the solution
bash
dotnet build


** 4. Run the application
bash
dotnet run --project src/FileChangeDetector.Web


** 5. Open browser
https://localhost:7059



### How to Use

## Step 1: Navigate to Analyzer
** Click "Analyze" in the navigation menu or "Start Analysis" on the home page.

## Step 2: Enter Directory Path
** Enter the full path to the directory you want to monitor:
- Windows: `C:\YourDocuments\Projects`
- Linux/Mac: `/home/user/documents`

## Step 3: Run Analysis
** Click "Run Analysis" button to scan the directory.

## Step 4: Review Results
** The application displays:
- New Files - Files that didn't exist in the previous snapshot
- Modified Files - Files with changed content (incremented version)
- Deleted Files - Files that existed before but are now missing
- Unchanged Files - Files with identical content



### Architecture

## Project Structure

FileChangeDetector/
├── src/
│   ├── FileChangeDetector.Web/          # Presentation Layer (MVC)
│   │   ├── Controllers/                 # MVC Controllers
│   │   ├── Views/                       # Razor Views
│   │   ├── Models/ViewModels/           # View Models
│   │   └── wwwroot/                     # Static files (CSS, JS)
│   │
│   ├── FileChangeDetector.Core/         # Business Logic Layer
│   │   ├── DTOs/                        # Data Transfer Objects
│   │   ├── Models/                      # Domain models (FileChangeType enum)
│   │   ├── Services/                    # Business logic services
│   │   ├── Helpers/                     # Utility classes
│   │   └── Extensions/                  # DI configuration
│   │
│   └── FileChangeDetector.Storage/      # Data Access Layer
│       ├── Models/                      # Storage models
│       ├── Interfaces/                  # Repository interfaces
│       ├── Repositories/                # Repository implementations
│       └── Extensions/                  # DI configuration
│
├── docs/
│   └── solution-description.md          # Detailed technical documentation
│
├── .gitignore
└── README.md


## Layer Dependencies

FileChangeDetector.Web
  ├── → FileChangeDetector.Core
  └── → FileChangeDetector.Storage

FileChangeDetector.Core
  └── → FileChangeDetector.Storage

FileChangeDetector.Storage
  └── (no dependencies)




### Technical Details

## Technology Stack

| Component | Technology |
|-----------|-----------|
| Framework | ASP.NET Core 8.0 MVC |
| Language | C# 12 |
| UI Framework | Bootstrap 5.3.3 |
| Icons | Font Awesome 6.5.1 |
| Hash Algorithm | SHA256 |
| Persistence | JSON (System.Text.Json) |
| Architecture | Three-Layer (Web / Core / Storage) |

### How It Works

** 1. First Run
   - Scans all files in the specified directory (recursively)
   - Computes SHA256 hash for each file
   - Saves snapshot to `App_Data/snapshots/{hash}.json`
   - All files are marked as "New" with version 1

** 2. Subsequent Runs
   - Loads previous snapshot from JSON
   - Scans current directory state
   - Compares file hashes to detect changes:
     - **New**: File exists now but not in previous snapshot
     - **Modified**: File exists in both snapshots but hash differs (version +1)
     - **Deleted**: File existed in previous snapshot but not now
     - **Unchanged**: File hash is identical
   - Saves updated snapshot with new versions

** 3. Versioning Logic
csharp
   // New file
   Version = 1
   
   // Modified file
   Version = PreviousVersion + 1
   
   // Unchanged file
   Version = PreviousVersion (no change)


### Configuration

## appsettings.json
json
{
  "ApplicationSettings": {
    "MaxFileSizeMB": 50,
    "MaxFilesPerDirectory": 100,
    "SnapshotStoragePath": "App_Data/snapshots"
  }
}


### Specifications

| Parameter | Value | Description |
|-----------|-------|-------------|
| Max File Size | 50 MB | Files larger than this are skipped |
| Max Files | 100 per directory | Recommended limit |
| Execution Mode | Manual | Triggered by button click |
| Hash Algorithm | SHA256 | Content comparison |
| Storage Format | JSON | No database required |




## 🚨 Limitations

### Known Limitations

** 1. File Size Limit
   - Files larger than 50 MB are automatically skipped during analysis
   - This is by design (as per requirements)

** 2. Performance
   - Large directories (>100 files) may experience slower performance
   - SHA256 hashing is CPU-intensive for large files

** 3. Concurrency
   - Not designed for multi-user concurrent access to the same directory
   - JSON storage uses last-write-wins strategy

** 4. File Access
   - Requires read permissions for the target directory
   - Files locked by other processes are skipped (no error thrown)

** 5. Storage
   - Snapshots are stored in `App_Data/snapshots/` directory
   - No automatic cleanup of old snapshots
   - JSON files can grow large for directories with many files

** 6. Network Paths
   - UNC paths (`\\server\share`) are supported but may be slow
   - Network authentication issues may occur



### Testing

## Manual Testing

# Test 1: First Run
bash
1. Enter path: C:\TestDirectory
2. Click "Run Analysis"
3. Expected: All files shown as "New" with version 1


# Test 2: Add New File
bash
1. Run analysis on C:\TestDirectory
2. Add new file: test.txt
3. Run analysis again
4. Expected: test.txt shown as "New" (v1), others "Unchanged"


# Test 3: Modify File
bash
1. Run analysis on C:\TestDirectory
2. Edit existing file content
3. Run analysis again
4. Expected: Modified file version incremented (v1 → v2)


# Test 4: Delete File
bash
1. Run analysis on C:\TestDirectory
2. Delete a file
3. Run analysis again
4. Expected: File shown in "Deleted Files" section


# Test 5: Large File Skip
bash
1. Add file larger than 50 MB
2. Run analysis
3. Expected: Large file is ignored (not in results)




### Sample Test Directory

Create a test directory with the following structure:

C:\TestDirectory\
├── document.txt
├── image.png
├── subfolder\
│   ├── notes.md
│   └── data.json
└── report.pdf


Run analysis multiple times while:
- Adding new files
- Modifying existing files
- Deleting files
- Renaming files (shows as Delete + New)




### Contributing

This project was developed as a coding task for **PUXDesign**. 

### Development Setup

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/my-feature`
3. Commit changes: `git commit -m "Add my feature"`
4. Push to branch: `git push origin feature/my-feature`
5. Submit a pull request



**Built with using ASP.NET Core 8.0**

