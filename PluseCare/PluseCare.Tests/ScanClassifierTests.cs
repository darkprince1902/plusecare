using PluseCare.Models;
using PluseCare.Services;
using Xunit;

namespace PluseCare.Tests;

public class ScanClassifierTests
{
    [Theory]
    [InlineData(@"C:\Users\Alex\Downloads\notes.tmp", ScanCategory.Temporary)]
    [InlineData(@"C:\Users\Alex\Downloads\notes.temp", ScanCategory.Temporary)]
    [InlineData(@"C:\Users\Alex\AppData\Local\Temp\abc.bin", ScanCategory.Temporary)]
    [InlineData(@"C:\Users\Alex\AppData\Local\Microsoft\Windows\INetCache\IE\xyz.dat", ScanCategory.Cache)]
    [InlineData(@"C:\Users\Alex\AppData\Local\SomeApp\Cache\blob.bin", ScanCategory.Cache)]
    public void Classify_DetectsTempAndCacheFiles(string path, ScanCategory expected)
    {
        Assert.Equal(expected, ScanClassifier.Classify(path));
    }

    [Fact]
    public void Classify_ReturnsNullForOrdinaryFiles()
    {
        Assert.Null(ScanClassifier.Classify(@"C:\Users\Alex\Documents\report.docx"));
    }

    [Theory]
    [InlineData(524_288_000, true)]   // exactly 500 MB
    [InlineData(524_287_999, false)]  // just under 500 MB
    [InlineData(1_000_000_000, true)]
    public void IsLargeFile_UsesThreshold(long sizeBytes, bool expected)
    {
        Assert.Equal(expected, ScanClassifier.IsLargeFile(sizeBytes));
    }

    [Fact]
    public void IsProtectedPath_FlagsWindowsAndProgramFiles()
    {
        const string windows = @"C:\Windows";
        const string programFiles = @"C:\Program Files";
        const string programFilesX86 = @"C:\Program Files (x86)";

        Assert.True(ScanClassifier.IsProtectedPath(@"C:\Windows\System32\drivers\etc\hosts", windows, programFiles, programFilesX86));
        Assert.True(ScanClassifier.IsProtectedPath(@"C:\Program Files\Contoso\app.exe", windows, programFiles, programFilesX86));
        Assert.False(ScanClassifier.IsProtectedPath(@"C:\Users\Alex\AppData\Local\Temp\abc.tmp", windows, programFiles, programFilesX86));
    }
}
