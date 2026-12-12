# PluseCare — Windows starter prototype

## Project structure
- `PluseCare.Core/` — cross-platform class library (.NET 8, no WPF). Scanning,
  classification rules, and formatting logic live here so they're easy to unit test.
- `PluseCare/` — the WPF desktop app (`net8.0-windows`). References `PluseCare.Core`
  and additionally handles anything Windows-only, like moving files to the Recycle Bin.
- `PluseCare.Tests/` — xUnit tests against `PluseCare.Core`.
- `.github/workflows/build-windows.yml` — CI: restore, build, test, publish, sign, package.

## Requirements
- Windows 10 or Windows 11 (to run the app)
- .NET 8 SDK
- Visual Studio 2022 with .NET desktop development, or the .NET CLI

## Run
Open `PluseCare.sln` in Visual Studio and press F5, or run:
```powershell
dotnet restore
dotnet run --project .\PluseCare\PluseCare.csproj
```

## Test
```powershell
dotnet test .\PluseCare.Tests\PluseCare.Tests.csproj
```

## Build a portable .exe yourself
```powershell
dotnet publish PluseCare\PluseCare.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

## Install on Windows
The GitHub Actions workflow creates `PluseCare-Setup-<version>-win-x64.exe`.
Download and run it to install PluseCare for your Windows user; no administrator
access is required. The installer adds a Start Menu shortcut, with an optional
desktop shortcut, and supports uninstalling from Windows Settings.

## Continuous Integration
Pushing to `main`/`master`, opening a PR, or running the workflow manually triggers
`.github/workflows/build-windows.yml` on a hosted Windows runner:
1. **Restore & build** the whole solution (`dotnet build PluseCare.sln`).
2. **Test** `PluseCare.Tests` and upload the `.trx` results as a build artifact.
3. **Publish** a self-contained, single-file `win-x64` executable.
4. **Sign** `PluseCare.exe` with `signtool`.
5. **Build an installer** with Inno Setup and package the portable exe into a
   versioned zip + a `.sha256` checksum file. Both the installer and portable
   package are uploaded as the `PluseCare-win-x64` artifact.
6. Pushing a tag like `v1.2.0` additionally creates a GitHub Release with the
   installer and portable package attached.

### Setting up real code signing
Without any setup, step 4 above signs with a **temporary self-signed certificate** it
generates on the runner — the signature is real and verifiable, but Windows will show
it as "Unknown Publisher" rather than trusted, since self-signed certs aren't chained
to a trusted root.

To sign with a real certificate (from a CA, or a code-signing service such as Azure
Trusted Signing / SignPath / DigiCert / Sectigo):
1. Export your certificate as a `.pfx` file (with its private key and a password).
2. Base64-encode it: `[Convert]::ToBase64String([IO.File]::ReadAllBytes("cert.pfx")) | Set-Clipboard` (PowerShell) or `base64 -w0 cert.pfx` (Linux/macOS).
3. In the repo, go to **Settings → Secrets and variables → Actions** and add:
   - `CODE_SIGN_PFX_BASE64` — the base64 string from step 2
   - `CODE_SIGN_PFX_PASSWORD` — the PFX's password
4. Re-run the workflow. It will detect the secrets and sign with that certificate instead.

## Included in this first implementation
- Scans current user's Temp, Local AppData, and user profile folders
- Flags likely temporary files and cache folders
- Finds exact duplicates using SHA-256 (files grouped by size before hashing)
- Lists files at least 500 MB
- Lets the user select results and move them to Windows Recycle Bin

## Safety and limitations
This is an early prototype, not yet a production cleaner. Cache and temporary classification is heuristic; some files may be in use or needed by applications. Review every path before selecting files. The app excludes Windows and Program Files paths, skips inaccessible files, and asks for confirmation before cleanup. Recycle Bin behavior can vary by location and file permissions.

The initial scan can be slow because it walks user-profile folders and hashes same-size file groups. Production work should add a folder/drive picker, exclusions, duplicate-group "keep one" workflow, progress/cancel control, app-specific cache rules, more test coverage, logging, and a real production code-signing certificate.

## Architecture
- `PluseCare.Core/Models/ScanItem.cs`: scan result model
- `PluseCare.Core/Services/ScanClassifier.cs`: pure temp/cache/large-file/protected-path rules (unit tested)
- `PluseCare.Core/Services/ScannerService.cs`: enumeration, duplicate hashing, orchestration over `ScanClassifier`
- `PluseCare.Core/Utilities/FormatUtils.cs`: human-readable byte-size formatting (unit tested)
- `PluseCare/Services/CleanupService.cs`: reversible deletion through the Recycle Bin (Windows-only)
- `PluseCare/MainWindow.xaml(.cs)`: dashboard UI and orchestration
