using TreeExplorer.Services;
using TreeExplorer.Tests.Fakes;
using TreeExplorer.Tests.Helpers;
using Xunit;

namespace TreeExplorer.Tests;

/// <summary>Тесты сервиса поиска (поверхностный поиск по первому уровню каталога).</summary>
public class FileSearchServiceTests
{
    private static FileSearchService CreateService()
    {
        var icons = new NullIconProvider();
        return new FileSearchService(icons, new FakeDirectoryLoader());
    }

    [Fact]
    [Trait("TestCase", "17")]
    public async Task Search_FindsFolderByKeyword_AndMarksItAsMatch()
    {
        using var dir = TempDirectory.CreateTestData();

        var root = await CreateService().SearchFirstLevelAsync(dir.Path, "Microsoft");

        Assert.NotNull(root);
        var child = Assert.Single(root!.Children);
        Assert.Equal("Microsoft Tools", child.Name);
        Assert.True(child.IsMatch);
        Assert.True(child.IsDirectory);
    }

    [Fact]
    [Trait("TestCase", "17")]
    public async Task Search_ReturnsExpandedAndLoadedRootNodeOfSearchedDirectory()
    {
        using var dir = TempDirectory.CreateTestData();

        var root = await CreateService().SearchFirstLevelAsync(dir.Path, "Docs");

        Assert.NotNull(root);
        Assert.Equal(dir.Path, root!.FullPath);
        Assert.True(root.IsExpanded);
        Assert.True(root.IsLoaded);
    }

    [Fact]
    [Trait("TestCase", "17")]
    public async Task Search_IsCaseInsensitive()
    {
        using var dir = TempDirectory.CreateTestData();

        var root = await CreateService().SearchFirstLevelAsync(dir.Path, "mIcRoSoFt");

        Assert.Equal(new[] { "Microsoft Tools" }, root!.Children.Select(c => c.Name).ToArray());
    }

    [Fact]
    [Trait("TestCase", "17")]
    public async Task Search_FindsFilesToo()
    {
        using var dir = TempDirectory.CreateTestData();

        var root = await CreateService().SearchFirstLevelAsync(dir.Path, "readme");

        var child = Assert.Single(root!.Children);
        Assert.Equal("readme.txt", child.Name);
        Assert.False(child.IsDirectory);
        Assert.True(child.IsMatch);
    }

    [Fact]
    [Trait("TestCase", "17")]
    public async Task Search_ReturnsFoldersBeforeFiles()
    {
        using var dir = new TempDirectory();
        dir.CreateFile("report-a.txt");
        dir.CreateDir("report-folder");

        var root = await CreateService().SearchFirstLevelAsync(dir.Path, "report");

        Assert.Equal(new[] { "report-folder", "report-a.txt" }, root!.Children.Select(c => c.Name).ToArray());
    }

    [Fact]
    [Trait("TestCase", "17")]
    public async Task Search_IsNotRecursive_OnlyFirstLevel()
    {
        using var dir = new TempDirectory();
        dir.CreateFile(@"Docs\inner-match.txt");

        var root = await CreateService().SearchFirstLevelAsync(dir.Path, "inner-match");

        Assert.Empty(root!.Children);
    }

    [Fact]
    [Trait("TestCase", "18")]
    public async Task Search_WithNoMatches_ReturnsRootWithoutChildren()
    {
        using var dir = TempDirectory.CreateTestData();

        var root = await CreateService().SearchFirstLevelAsync(dir.Path, "qwertyxyz");

        Assert.NotNull(root);
        Assert.Empty(root!.Children);
    }

    [Fact]
    [Trait("TestCase", "10")]
    public async Task Search_IgnoresHiddenItems()
    {
        using var dir = new TempDirectory();
        dir.CreateFile("secret-notes.txt", hidden: true);
        dir.CreateFile("secret-open.txt");

        var root = await CreateService().SearchFirstLevelAsync(dir.Path, "secret");

        Assert.Equal(new[] { "secret-open.txt" }, root!.Children.Select(c => c.Name).ToArray());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [Trait("TestCase", "08")]
    public async Task Search_WithEmptyPath_ReturnsNull(string? path)
    {
        var result = await CreateService().SearchFirstLevelAsync(path!, "x");

        Assert.Null(result);
    }

    [Fact]
    [Trait("TestCase", "07")]
    public async Task Search_WithMissingDirectory_ReturnsNull()
    {
        var missing = Path.Combine(Path.GetTempPath(), "TreeExplorer_missing_" + Guid.NewGuid().ToString("N"));

        var result = await CreateService().SearchFirstLevelAsync(missing, "x");

        Assert.Null(result);
    }
}
