using TreeExplorer.Models;
using TreeExplorer.Services;
using TreeExplorer.Tests.Fakes;
using TreeExplorer.Tests.Helpers;
using Xunit;

namespace TreeExplorer.Tests;

/// <summary>Тесты загрузчика содержимого каталога (работают с реальным временным каталогом).</summary>
public class DirectoryLoaderServiceTests
{
    private static (DirectoryLoaderService Loader, FileSystemNode Node) Create(string path)
    {
        var loader = new DirectoryLoaderService(new NullIconProvider());
        var node = new FileSystemNode(path, true, new NullIconProvider(), loader);
        return (loader, node);
    }

    [Fact]
    [Trait("TestCase", "09")]
    public async Task LoadChildren_ReturnsFoldersBeforeFiles_WithAllVisibleItems()
    {
        using var dir = TempDirectory.CreateTestData();
        var (loader, node) = Create(dir.Path);

        await loader.LoadChildrenAsync(node);

        var names = node.Children.Select(c => c.Name).ToList();
        Assert.Equal(
            new[] { "Docs", "Images", "Microsoft Tools", "notes.docx", "readme.txt" },
            names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToArray());
        Assert.All(node.Children.Take(3), c => Assert.True(c.IsDirectory));   // сначала папки
        Assert.All(node.Children.Skip(3), c => Assert.False(c.IsDirectory));  // затем файлы
    }

    [Fact]
    [Trait("TestCase", "10")]
    public async Task LoadChildren_SkipsHiddenFiles()
    {
        using var dir = TempDirectory.CreateTestData();   // содержит hidden.txt с атрибутом Hidden
        var (loader, node) = Create(dir.Path);

        await loader.LoadChildrenAsync(node);

        Assert.DoesNotContain(node.Children, c => c.Name == "hidden.txt");
    }

    [Fact]
    [Trait("TestCase", "10")]
    public async Task LoadChildren_SkipsHiddenFolders()
    {
        using var dir = new TempDirectory();
        var hidden = dir.CreateDir("SecretFolder");
        dir.CreateDir("Visible");
        File.SetAttributes(hidden, FileAttributes.Hidden | FileAttributes.Directory);
        var (loader, node) = Create(dir.Path);

        await loader.LoadChildrenAsync(node);

        Assert.Equal(new[] { "Visible" }, node.Children.Select(c => c.Name).ToArray());
    }

    [Fact]
    [Trait("TestCase", "12")]
    public async Task LoadChildren_RemovesPlaceholder_AndMarksNodeAsLoaded()
    {
        using var dir = TempDirectory.CreateTestData();
        var (loader, node) = Create(dir.Path);
        Assert.Single(node.Children);        // до загрузки – только заглушка
        Assert.False(node.IsLoaded);

        await loader.LoadChildrenAsync(node);

        Assert.True(node.IsLoaded);
        Assert.All(node.Children, c => Assert.NotNull(c));   // заглушки (null) больше нет
    }

    [Fact]
    [Trait("TestCase", "13")]
    public async Task LoadChildren_CalledTwice_ReadsDiskOnlyOnce()
    {
        using var dir = new TempDirectory();
        dir.CreateFile("first.txt");
        var (loader, node) = Create(dir.Path);

        await loader.LoadChildrenAsync(node);
        dir.CreateFile("second.txt");              // появляется после первой загрузки
        await loader.LoadChildrenAsync(node);      // повторный вызов должен быть проигнорирован

        Assert.Equal(new[] { "first.txt" }, node.Children.Select(c => c.Name).ToArray());
    }

    [Fact]
    [Trait("TestCase", "12")]
    public async Task LoadChildren_ForFileNode_DoesNothing()
    {
        using var dir = new TempDirectory();
        var file = dir.CreateFile("a.txt");
        var loader = new DirectoryLoaderService(new NullIconProvider());
        var node = new FileSystemNode(file, false, new NullIconProvider(), loader);

        await loader.LoadChildrenAsync(node);

        Assert.False(node.IsLoaded);
        Assert.Empty(node.Children);
    }

    [Fact]
    [Trait("TestCase", "22")]
    public async Task LoadChildren_InaccessibleOrMissingDirectory_DoesNotThrow_AndLeavesNoChildren()
    {
        var missing = Path.Combine(Path.GetTempPath(), "TreeExplorer_missing_" + Guid.NewGuid().ToString("N"));
        var (loader, node) = Create(missing);

        var ex = await Record.ExceptionAsync(() => loader.LoadChildrenAsync(node));

        Assert.Null(ex);
        Assert.Empty(node.Children);
    }

    [Fact]
    [Trait("TestCase", "06")]
    public async Task LoadChildren_WorksWithCyrillicAndSpacesInPath()
    {
        using var dir = new TempDirectory();
        var cyr = dir.CreateDir("Колледж Макс");
        dir.CreateDir(@"Колледж Макс\Папка 1");
        dir.CreateFile(@"Колледж Макс\Калькулятор.docx");
        var (loader, node) = Create(cyr);

        await loader.LoadChildrenAsync(node);

        Assert.Equal(new[] { "Папка 1", "Калькулятор.docx" }, node.Children.Select(c => c.Name).ToArray());
    }
}
