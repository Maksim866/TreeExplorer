using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using TreeExplorer.Models;
using TreeExplorer.ViewModels;

namespace TreeExplorer.Views;

/// <summary>
/// Класс логики представления для главного окна.
/// После рефакторинга содержит только вызовы команд ViewModel – бизнес-логики здесь больше нет.
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    /// <summary>Обработчик нажатия кнопки поиска</summary>
    private async void OnSearchButtonClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            await vm.ApplySearchAsync();
        }
    }

    /// <summary>Обработчик кнопки «Перейти»</summary>
    private async void OnOpenPathClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            await vm.OpenPathAsync();
        }
    }

    /// <summary>Обработчик кнопки «Обзор...»</summary>
    private async void OnBrowseFolderClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel vm)
        {
            await vm.BrowseAsync();
        }
    }

    /// <summary>Обработчик двойного клика по элементу дерева (открытие файла)</summary>
    private async void OnTreeItemDoubleTapped(object? sender, TappedEventArgs e)
    {
        if (sender is TreeView treeView &&
            treeView.SelectedItem is FileSystemNode selectedNode &&
            DataContext is MainViewModel vm)
        {
            await vm.OpenFileAsync(selectedNode);
        }
    }
}
