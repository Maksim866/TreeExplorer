using System;
using System.IO;
using System.Threading.Tasks;
using TreeExplorer.Abstractions;
using TreeExplorer.Models;

namespace TreeExplorer.Services;

public class FileSearchService : IFileSearchService
{
    private readonly IIconProvider iconProvider;
    private readonly IDirectoryLoaderService directoryLoader;

    public FileSearchService(IIconProvider iconProvider, IDirectoryLoaderService directoryLoader)
    {
        this.iconProvider = iconProvider;
        this.directoryLoader = directoryLoader;
    }

    /// <summary>
    /// Выполняет поверхностный поиск совпадений в заданной директории.
    /// </summary>
    public async Task<FileSystemNode?> SearchFirstLevelAsync(string targetPath, string query)
    {
        if (string.IsNullOrWhiteSpace(targetPath) || !Directory.Exists(targetPath))
        {
            return null;
        }

        return await Task.Run(() =>
        {
            var rootDirNode = new FileSystemNode(targetPath, true, iconProvider, directoryLoader)
            {
                IsLoaded = true,
                IsExpanded = true
            };
            rootDirNode.Children.Clear();

            var dirInfo = new DirectoryInfo(targetPath);

            // 1. Поиск подпапок
            try
            {
                foreach (var subDir in dirInfo.GetDirectories())
                {
                    if (subDir.Attributes.HasFlag(FileAttributes.Hidden) ||
                        subDir.Attributes.HasFlag(FileAttributes.System))
                    {
                        continue;
                    }

                    if (subDir.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                    {
                        rootDirNode.Children.Add(
                            new FileSystemNode(subDir.FullName, true, iconProvider, directoryLoader) { IsMatch = true });
                    }
                }
            }
            catch (UnauthorizedAccessException) { }
            catch (Exception) { }

            // 2. Поиск файлов
            try
            {
                foreach (var file in dirInfo.GetFiles())
                {
                    if (file.Attributes.HasFlag(FileAttributes.Hidden) ||
                        file.Attributes.HasFlag(FileAttributes.System))
                    {
                        continue;
                    }

                    if (file.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                    {
                        var fileNode = new FileSystemNode(file.FullName, false, iconProvider, directoryLoader)
                        {
                            IsMatch = true
                        };
                        fileNode.Children.Clear();
                        rootDirNode.Children.Add(fileNode);
                    }
                }
            }
            catch (UnauthorizedAccessException) { }
            catch (Exception) { }

            return rootDirNode;
        });
    }
}
