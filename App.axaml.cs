using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using TreeExplorer.Abstractions;
using TreeExplorer.Services;
using TreeExplorer.ViewModels;
using TreeExplorer.Views;

namespace TreeExplorer;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            // Composition root – единственное место, где создаются конкретные реализации
            var window = new MainWindow();

            IIconProvider iconProvider = new WindowsIconProvider();
            IDirectoryLoaderService directoryLoader = new DirectoryLoaderService(iconProvider);
            IFileSearchService searchService = new FileSearchService(iconProvider, directoryLoader);
            IFileOpenerService fileOpener = new FileOpenerService();
            IFolderPickerService folderPicker = new FolderPickerService(window);

            window.DataContext = new MainViewModel(directoryLoader, searchService, fileOpener, folderPicker, iconProvider);
            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
