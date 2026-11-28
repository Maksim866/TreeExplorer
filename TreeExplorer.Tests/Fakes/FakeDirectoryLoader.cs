using TreeExplorer.Abstractions;
using TreeExplorer.Models;

namespace TreeExplorer.Tests.Fakes;

/// <summary>Заглушка загрузчика: запоминает вызовы и не обращается к диску.</summary>
public sealed class FakeDirectoryLoader : IDirectoryLoaderService
{
    public List<string> LoadedPaths { get; } = new();

    public Task LoadChildrenAsync(FileSystemNode parentNode)
    {
        LoadedPaths.Add(parentNode.FullPath);
        parentNode.Children.Clear();
        parentNode.IsLoaded = true;
        return Task.CompletedTask;
    }
}
