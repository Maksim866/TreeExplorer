using System;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using TreeExplorer.Abstractions;
using TreeExplorer.Constants;

namespace TreeExplorer.Services;

/// <summary>
/// Системный диалог выбора папки (код перенесён из обработчика MainWindow.OnBrowseFolderClick).
/// </summary>
public class FolderPickerService : IFolderPickerService
{
    private readonly TopLevel topLevel;

    public FolderPickerService(TopLevel topLevel)
    {
        this.topLevel = topLevel;
    }

    public async Task<string?> PickFolderAsync(string? startPath)
    {
        var options = new FolderPickerOpenOptions
        {
            Title = AppConstants.FolderPickerTitle,
            AllowMultiple = false
        };

        if (!string.IsNullOrWhiteSpace(startPath) && Directory.Exists(startPath))
        {
            try
            {
                var startFolder = await topLevel.StorageProvider.TryGetFolderFromPathAsync(startPath);
                if (startFolder != null)
                {
                    options.SuggestedStartLocation = startFolder;
                }
            }
            catch
            {
                // Игнорируем ошибки при получении начальной папки
            }
        }

        var folders = await topLevel.StorageProvider.OpenFolderPickerAsync(options);
        if (folders.Count == 0)
        {
            return null;
        }

        var selectedFolder = folders[0];

        // Надёжный способ извлечения пути для Windows (включая кириллицу)
        string localPath = selectedFolder.Path.IsAbsoluteUri
            ? Uri.UnescapeDataString(selectedFolder.Path.LocalPath)
            : selectedFolder.Path.ToString();

        return string.IsNullOrWhiteSpace(localPath) ? null : localPath;
    }
}
