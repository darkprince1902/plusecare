# PluseCare — Windows starter prototype

## Requirements
- Windows 10 or Windows 11
- .NET 8 SDK
- Visual Studio 2022 with .NET desktop development, or the .NET CLI

## Run
Open `PluseCare.sln` in Visual Studio and press F5, or run:
```powershell
dotnet restore
dotnet run --project .\PluseCare\PluseCare.csproj
```

## Included in this first implementation
- Scans current user's Temp, Local AppData, and user profile folders
- Flags likely temporary files and cache folders
- Finds exact duplicates using SHA-256 (files grouped by size before hashing)
- Lists files at least 500 MB
- Lets the user select results and move them to Windows Recycle Bin

## Safety and limitations
This is an early prototype, not yet a production cleaner. Cache and temporary classification is heuristic; some files may be in use or needed by applications. Review every path before selecting files. The app excludes Windows and Program Files paths, skips inaccessible files, and asks for confirmation before cleanup. Recycle Bin behavior can vary by location and file permissions.

The initial scan can be slow because it walks user-profile folders and hashes same-size file groups. Production work should add a folder/drive picker, exclusions, duplicate-group "keep one" workflow, progress/cancel control, app-specific cache rules, tests, logging, and a signed installer.

## Architecture
- `Models/ScanItem.cs`: scan result model
- `Services/ScannerService.cs`: enumeration, categorization, large-file discovery and duplicate hashing
- `Services/CleanupService.cs`: reversible deletion through the Recycle Bin
- `MainWindow.xaml`: dashboard UI
- `MainWindow.xaml.cs`: user interaction and orchestration
