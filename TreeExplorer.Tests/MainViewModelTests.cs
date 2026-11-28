using TreeExplorer.Models;
using TreeExplorer.Tests.Fakes;
using TreeExplorer.Tests.Helpers;
using TreeExplorer.ViewModels;
using Xunit;

namespace TreeExplorer.Tests;

/// <summary>Модульные тесты логики главного окна (MainViewModel) без UI.</summary>
public class MainViewModelTests
{
    private readonly FakeDirectoryLoader loader = new();
    private readonly FakeFileSearchService search = new();
    private readonly FakeFileOpener opener = new();
    private readonly FakeFolderPicker picker = new();
    private readonly NullIconProvider icons = new();

    private MainViewModel CreateVm() => new(loader, search, opener, picker, icons);

    private FileSystemNode CreateNode(string path, bool isDirectory) => new(path, isDirectory, icons, loader);

    // ---------- Открытие каталога (кнопка «Перейти») ----------

    [Fact]
    [Trait("TestCase", "05")]
    public async Task OpenPath_ExistingDirectory_BuildsExpandedRootNode()
    {
        using var dir = TempDirectory.CreateTestData();
        var vm = CreateVm();
        vm.CurrentPath = dir.Path;

        await vm.OpenPathAsync();

        var root = Assert.Single(vm.RootNodes);
        Assert.Equal(dir.Path, root.FullPath);
        Assert.True(root.IsDirectory);
        Assert.True(root.IsExpanded);
        Assert.Contains(dir.Path, loader.LoadedPaths);   // содержимое корня было загружено
    }

    [Fact]
    [Trait("TestCase", "08")]
    public async Task OpenPath_EmptyPath_DoesNothing()
    {
        var vm = CreateVm();
        vm.CurrentPath = "";

        await vm.OpenPathAsync();

        Assert.Empty(vm.RootNodes);
        Assert.Empty(loader.LoadedPaths);
    }

    [Fact]
    [Trait("TestCase", "07")]
    public async Task OpenPath_NonExistentPath_KeepsPreviousTree()
    {
        using var dir = TempDirectory.CreateTestData();
        var vm = CreateVm();
        vm.CurrentPath = dir.Path;
        await vm.OpenPathAsync();
        var before = vm.RootNodes[0];

        vm.CurrentPath = @"Z:\NoSuchFolder\";
        await vm.OpenPathAsync();

        var after = Assert.Single(vm.RootNodes);
        Assert.Same(before, after);
    }

    [Fact]
    [Trait("TestCase", "17")]
    public async Task OpenPath_WithSearchTextPresent_ShowsSearchResult()
    {
        using var dir = TempDirectory.CreateTestData();
        var found = CreateNode(dir.Path, true);
        search.Result = found;
        var vm = CreateVm();
        vm.CurrentPath = dir.Path;
        vm.SearchText = "Microsoft";

        await vm.OpenPathAsync();

        Assert.Same(found, Assert.Single(vm.RootNodes));
        Assert.Equal((dir.Path, "Microsoft"), Assert.Single(search.Calls));
    }

    // ---------- Выбор папки через «Обзор...» ----------

    [Fact]
    [Trait("TestCase", "02")]
    public async Task Browse_PickedFolder_SetsCurrentPathAndBuildsTree()
    {
        using var dir = TempDirectory.CreateTestData();
        picker.PathToReturn = dir.Path;
        var vm = CreateVm();

        await vm.BrowseAsync();

        Assert.Equal(dir.Path, vm.CurrentPath);
        Assert.Equal(dir.Path, Assert.Single(vm.RootNodes).FullPath);
    }

    [Fact]
    [Trait("TestCase", "03")]
    public async Task Browse_CancelledDialog_ChangesNothing()
    {
        picker.PathToReturn = null;     // пользователь нажал «Отмена»
        var vm = CreateVm();
        vm.CurrentPath = "";

        await vm.BrowseAsync();

        Assert.Equal(1, picker.Calls);
        Assert.Equal("", vm.CurrentPath);
        Assert.Empty(vm.RootNodes);
    }

    [Fact]
    [Trait("TestCase", "02")]
    public async Task Browse_PassesCurrentPathAsStartLocation()
    {
        picker.PathToReturn = null;
        var vm = CreateVm();
        vm.CurrentPath = @"C:\Program Files";

        await vm.BrowseAsync();

        Assert.Equal(@"C:\Program Files", picker.LastStartPath);
    }

    // ---------- «Сделать корнем» ----------

    [Fact]
    [Trait("TestCase", "14")]
    public async Task SetAsRoot_Directory_ChangesCurrentPath_ClearsSearch_AndRebuildsTree()
    {
        using var dir = TempDirectory.CreateTestData();
        var sub = Path.Combine(dir.Path, "Microsoft Tools");
        var vm = CreateVm();
        vm.SearchText = "something";

        await vm.SetAsRootAsync(CreateNode(sub, true));

        Assert.Equal(sub, vm.CurrentPath);
        Assert.Equal("", vm.SearchText);
        Assert.Equal(sub, Assert.Single(vm.RootNodes).FullPath);
    }

    [Fact]
    [Trait("TestCase", "21")]
    public async Task SetAsRoot_UpdatesCurrentPathShownInFooter()
    {
        using var dir = TempDirectory.CreateTestData();
        var docs = Path.Combine(dir.Path, "Docs");
        var vm = CreateVm();

        await vm.SetAsRootAsync(CreateNode(docs, true));

        Assert.Equal(docs, vm.CurrentPath);
    }

    [Fact]
    [Trait("TestCase", "15")]
    public async Task SetAsRoot_File_IsIgnored()
    {
        using var dir = TempDirectory.CreateTestData();
        var file = Path.Combine(dir.Path, "readme.txt");
        var vm = CreateVm();
        vm.CurrentPath = "";

        await vm.SetAsRootAsync(CreateNode(file, false));

        Assert.Equal("", vm.CurrentPath);
        Assert.Empty(vm.RootNodes);
    }

    [Fact]
    [Trait("TestCase", "15")]
    public async Task SetAsRoot_NullOrMissingDirectory_IsIgnored()
    {
        var vm = CreateVm();

        await vm.SetAsRootAsync(null);
        await vm.SetAsRootAsync(CreateNode(@"Z:\NoSuchFolder", true));

        Assert.Empty(vm.RootNodes);
        Assert.Equal("", vm.CurrentPath);
    }

    [Fact]
    [Trait("TestCase", "16")]
    public async Task SetAsRoot_ThenSearch_UsesNewRootPath()
    {
        using var dir = TempDirectory.CreateTestData();
        var sub = Path.Combine(dir.Path, "Microsoft Tools");
        var vm = CreateVm();
        await vm.SetAsRootAsync(CreateNode(sub, true));
        search.Result = CreateNode(sub, true);
        vm.SearchText = "Reports";

        await vm.ApplySearchAsync();

        Assert.Equal((sub, "Reports"), Assert.Single(search.Calls));
    }

    // ---------- Поиск и сброс поиска ----------

    [Fact]
    [Trait("TestCase", "17")]
    public async Task ApplySearch_TrimsQuery_AndShowsResultNode()
    {
        using var dir = TempDirectory.CreateTestData();
        var found = CreateNode(dir.Path, true);
        search.Result = found;
        var vm = CreateVm();
        vm.CurrentPath = dir.Path;
        vm.SearchText = "  Microsoft  ";

        await vm.ApplySearchAsync();

        Assert.Equal((dir.Path, "Microsoft"), Assert.Single(search.Calls));
        Assert.Same(found, Assert.Single(vm.RootNodes));
    }

    [Fact]
    [Trait("TestCase", "18")]
    public async Task ApplySearch_WhenServiceReturnsNull_ClearsTree()
    {
        using var dir = TempDirectory.CreateTestData();
        search.Result = null;
        var vm = CreateVm();
        vm.CurrentPath = dir.Path;
        await vm.OpenPathAsync();
        vm.SearchText = "abc";

        await vm.ApplySearchAsync();

        Assert.Empty(vm.RootNodes);
    }

    [Fact]
    [Trait("TestCase", "19")]
    public async Task ApplySearch_EmptyQuery_RestoresOriginalTree()
    {
        using var dir = TempDirectory.CreateTestData();
        var vm = CreateVm();
        vm.CurrentPath = dir.Path;
        await vm.OpenPathAsync();
        var original = vm.RootNodes[0];

        search.Result = CreateNode(dir.Path, true);
        vm.SearchText = "Microsoft";
        await vm.ApplySearchAsync();
        Assert.NotSame(original, vm.RootNodes[0]);       // показан результат поиска

        vm.SearchText = "";
        await vm.ApplySearchAsync();                     // очистили поле и нажали «Найти»

        Assert.Same(original, Assert.Single(vm.RootNodes));
    }

    [Fact]
    [Trait("TestCase", "23")]
    public async Task ApplySearch_WhileSearching_SecondCallIsIgnored()
    {
        using var dir = TempDirectory.CreateTestData();
        search.Gate = new TaskCompletionSource<bool>();
        search.Result = CreateNode(dir.Path, true);
        var vm = CreateVm();
        vm.CurrentPath = dir.Path;
        vm.SearchText = "a";

        var first = vm.ApplySearchAsync();          // поиск «завис» на Gate
        Assert.True(vm.IsSearching);
        await vm.ApplySearchAsync();                // повторный запуск – должен быть проигнорирован

        Assert.Single(search.Calls);

        search.Gate.SetResult(true);
        await first;
        Assert.False(vm.IsSearching);
    }

    [Fact]
    [Trait("TestCase", "23")]
    public async Task ApplySearch_WhenServiceThrows_ResetsIsSearchingFlag()
    {
        using var dir = TempDirectory.CreateTestData();
        search.ExceptionToThrow = new InvalidOperationException("boom");
        var vm = CreateVm();
        vm.CurrentPath = dir.Path;
        vm.SearchText = "a";

        await Assert.ThrowsAsync<InvalidOperationException>(() => vm.ApplySearchAsync());

        Assert.False(vm.IsSearching);       // блок finally снял блокировку
    }

    // ---------- Открытие файла ----------

    [Fact]
    [Trait("TestCase", "20")]
    public async Task OpenFile_File_CallsOpenerWithFullPath()
    {
        var vm = CreateVm();

        await vm.OpenFileAsync(CreateNode(@"D:\TestData\readme.txt", false));

        Assert.Equal(new[] { @"D:\TestData\readme.txt" }, opener.OpenedFiles);
    }

    [Fact]
    [Trait("TestCase", "20")]
    public async Task OpenFile_DirectoryOrNull_DoesNotCallOpener()
    {
        var vm = CreateVm();

        await vm.OpenFileAsync(CreateNode(@"D:\TestData\Docs", true));
        await vm.OpenFileAsync(null);

        Assert.Empty(opener.OpenedFiles);
    }
}
