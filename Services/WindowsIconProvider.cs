using Avalonia.Media.Imaging;
using TreeExplorer.Abstractions;

namespace TreeExplorer.Services;

/// <summary>
/// Реализация IIconProvider поверх статического WindowsFileIconProvider.
/// </summary>
public class WindowsIconProvider : IIconProvider
{
    public Bitmap? GetIcon(string path, bool isFolder) => WindowsFileIconProvider.GetIcon(path, isFolder);
}
