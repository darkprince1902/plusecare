namespace PluseCare.Utilities;

public static class FormatUtils
{
    static readonly string[] Units = { "B", "KB", "MB", "GB", "TB" };

    /// <summary>Formats a byte count as a human-readable size, e.g. 1536 -> "1.5 KB".</summary>
    public static string FormatBytes(long bytes)
    {
        double n = bytes;
        int i = 0;
        while (n >= 1024 && i < Units.Length - 1) { n /= 1024; i++; }
        return $"{n:N1} {Units[i]}";
    }
}
