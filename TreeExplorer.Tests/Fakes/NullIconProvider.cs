using Avalonia.Media.Imaging;
using TreeExplorer.Abstractions;

namespace TreeExplorer.Tests.Fakes;

/// <summary>Заглушка: значки не нужны (и не требуют Avalonia/Windows Shell).</summary>
public sealed class NullIconProvider : IIconProvider
{
    public Bitmap? GetIcon(string path, bool isFolder) => null;
}
