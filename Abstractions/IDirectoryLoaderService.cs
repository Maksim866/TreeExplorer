using System.Threading.Tasks;
using TreeExplorer.Models;

namespace TreeExplorer.Abstractions;

/// <summary>
/// Загрузка содержимого каталога в узел дерева (ленивая загрузка).
/// </summary>
public interface IDirectoryLoaderService
{
    Task LoadChildrenAsync(FileSystemNode parentNode);
}
