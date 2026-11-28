using TreeExplorer.Abstractions;

namespace TreeExplorer.Tests.Fakes;

/// <summary>Заглушка диалога выбора папки: возвращает заданный путь или null (отмена).</summary>
public sealed class FakeFolderPicker : IFolderPickerService
{
    public string? PathToReturn { get; set; }
    public string? LastStartPath { get; private set; }
    public int Calls { get; private set; }

    public Task<string?> PickFolderAsync(string? startPath)
    {
        Calls++;
        LastStartPath = startPath;
        return Task.FromResult(PathToReturn);
    }
}
