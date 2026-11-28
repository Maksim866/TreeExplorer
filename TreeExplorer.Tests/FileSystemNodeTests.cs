using TreeExplorer.Models;
using TreeExplorer.Tests.Fakes;
using Xunit;

namespace TreeExplorer.Tests;

/// <summary>Модульные тесты модели узла дерева (FileSystemNode).</summary>
public class FileSystemNodeTests
{
    private static FileSystemNode CreateNode(string path, bool isDirectory, FakeDirectoryLoader? loader = null)
        => new(path, isDirectory, new NullIconProvider(), loader ?? new FakeDirectoryLoader());

    [Fact]
    [Trait("TestCase", "09")]
    public void Directory_HasPlaceholderChild_SoThatExpanderIsShown()
    {
        var node = CreateNode(@"C:\Folder\Sub", isDirectory: true);

        Assert.Single(node.Children);   // заглушка (null) – чтобы отображалась стрелка раскрытия
        Assert.False(node.IsLoaded);
    }

    [Fact]
    [Trait("TestCase", "09")]
    public void File_HasNoChildren()
    {
        var node = CreateNode(@"C:\Folder\readme.txt", isDirectory: false);

        Assert.Empty(node.Children);
        Assert.False(node.IsDirectory);
        Assert.Equal("readme.txt", node.Name);
    }

    [Fact]
    [Trait("TestCase", "04")]
    public void DriveRoot_UsesFullPathAsName()
    {
        var node = CreateNode(@"C:\", isDirectory: true);

        Assert.Equal(@"C:\", node.Name);
    }

    [Fact]
    [Trait("TestCase", "12")]
    public void Expanding_UnloadedDirectory_TriggersLazyLoad()
    {
        var loader = new FakeDirectoryLoader();
        var node = CreateNode(@"C:\Folder", isDirectory: true, loader);

        node.IsExpanded = true;

        Assert.Equal(new[] { @"C:\Folder" }, loader.LoadedPaths);
    }

    [Fact]
    [Trait("TestCase", "13")]
    public void Expanding_AlreadyLoadedDirectory_DoesNotLoadAgain()
    {
        var loader = new FakeDirectoryLoader();
        var node = CreateNode(@"C:\Folder", isDirectory: true, loader);
        node.IsLoaded = true;

        node.IsExpanded = true;

        Assert.Empty(loader.LoadedPaths);
    }

    [Fact]
    [Trait("TestCase", "12")]
    public void Expanding_File_DoesNotTriggerLoad()
    {
        var loader = new FakeDirectoryLoader();
        var node = CreateNode(@"C:\Folder\a.txt", isDirectory: false, loader);

        node.IsExpanded = true;

        Assert.Empty(loader.LoadedPaths);
    }
}
