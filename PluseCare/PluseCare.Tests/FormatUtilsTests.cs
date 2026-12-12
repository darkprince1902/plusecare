using PluseCare.Utilities;
using Xunit;

namespace PluseCare.Tests;

public class FormatUtilsTests
{
    [Theory]
    [InlineData(0, "0.0 B")]
    [InlineData(512, "512.0 B")]
    [InlineData(1024, "1.0 KB")]
    [InlineData(1536, "1.5 KB")]
    [InlineData(1024L * 1024, "1.0 MB")]
    [InlineData(1024L * 1024 * 1024, "1.0 GB")]
    public void FormatBytes_ReturnsHumanReadableSize(long bytes, string expected)
    {
        Assert.Equal(expected, FormatUtils.FormatBytes(bytes));
    }
}
