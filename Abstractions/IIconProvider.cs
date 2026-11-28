using Avalonia.Media.Imaging;

namespace TreeExplorer.Abstractions;

/// <summary>
/// Поставщик значков файлов и папок (в тестах заменяется заглушкой).
/// </summary>
public interface IIconProvider
{
    Bitmap? GetIcon(string path, bool isFolder);
}
