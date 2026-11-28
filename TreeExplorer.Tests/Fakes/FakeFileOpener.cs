using TreeExplorer.Abstractions;

namespace TreeExplorer.Tests.Fakes;

public sealed class FakeFileOpener : IFileOpenerService
{
    public List<string> OpenedFiles { get; } = new();

    public Task OpenFileWithDefaultProgramAsync(string filePath)
    {
        OpenedFiles.Add(filePath);
        return Task.CompletedTask;
    }
}
