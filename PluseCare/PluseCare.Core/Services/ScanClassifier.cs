using PluseCare.Models;

namespace PluseCare.Services;

/// <summary>
/// Pure, side-effect-free classification rules used by <see cref="ScannerService"/>.
/// Kept separate (and filesystem-free) so these rules can be unit tested directly.
/// </summary>
public static class ScanClassifier
{
    public const long LargeFileThresholdBytes = 500L * 1024 * 1024;

    /// <summary>
    /// Classifies a path as Temporary, Cache, or neither, based on its name/location.
    /// Returns null when the path doesn't match either rule.
    /// </summary>
    public static ScanCategory? Classify(string path)
    {
        bool temp = path.Contains("\\Temp\\", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase)
                 || path.EndsWith(".temp", StringComparison.OrdinalIgnoreCase);
        if (temp) return ScanCategory.Temporary;

        bool cache = path.Contains("\\Cache\\", StringComparison.OrdinalIgnoreCase)
                  || path.Contains("\\INetCache\\", StringComparison.OrdinalIgnoreCase);
        if (cache) return ScanCategory.Cache;

        return null;
    }

    public static bool IsLargeFile(long sizeBytes) => sizeBytes >= LargeFileThresholdBytes;

    /// <summary>
    /// True if a path falls under Windows, Program Files, or Program Files (x86).
    /// Takes the special-folder paths as parameters (rather than reading them itself)
    /// so this rule can be tested without depending on the host OS.
    /// </summary>
    public static bool IsProtectedPath(string path, string windowsDir, string programFilesDir, string? programFilesX86Dir)
    {
        if (string.IsNullOrEmpty(path)) return false;
        if (!string.IsNullOrEmpty(windowsDir) && path.StartsWith(windowsDir, StringComparison.OrdinalIgnoreCase)) return true;
        if (!string.IsNullOrEmpty(programFilesDir) && path.StartsWith(programFilesDir, StringComparison.OrdinalIgnoreCase)) return true;
        if (!string.IsNullOrEmpty(programFilesX86Dir) && path.StartsWith(programFilesX86Dir, StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }
}
