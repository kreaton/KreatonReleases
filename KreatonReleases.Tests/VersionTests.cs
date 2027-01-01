using KreatonReleases;

namespace KreatonReleases.Tests;

public class VersionTests
{
    [Theory]
    [InlineData("v1.0.10", "1.0.9", 1)]
    [InlineData("1.2.0", "v1.2.0", 0)]
    [InlineData("1.0.0-beta.2", "1.0.0", -1)]
    [InlineData("2.0", "1.9.9", 1)]
    public void Compare_orders_release_tags(string a, string b, int expected) =>
        Assert.Equal(expected, Math.Sign(VersionUtil.Compare(a, b)));

    [Fact]
    public void Version_columns_sort_by_number_with_missing_versions_first()
    {
        var keys = new[] { "1.0.10", null, "1.0.9", "v2.0.0", "" }.Select(v => new VersionKey(v)).Order().Select(k => k.Text ?? "");
        Assert.Equal(["", "", "1.0.9", "1.0.10", "v2.0.0"], keys);
    }
}
