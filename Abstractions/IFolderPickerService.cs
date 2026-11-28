using System.Threading.Tasks;

namespace TreeExplorer.Abstractions;

/// <summary>
/// Выбор папки пользователем (системный диалог). Возвращает null, если выбор отменён.
/// </summary>
public interface IFolderPickerService
{
    Task<string?> PickFolderAsync(string? startPath);
}
