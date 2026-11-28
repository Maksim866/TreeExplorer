using System.Threading.Tasks;
using TreeExplorer.Models;

namespace TreeExplorer.Abstractions;

/// <summary>
/// Поиск файлов и папок по ключевому слову на первом уровне каталога.
/// </summary>
public interface IFileSearchService
{
    Task<FileSystemNode?> SearchFirstLevelAsync(string targetPath, string query);
}
