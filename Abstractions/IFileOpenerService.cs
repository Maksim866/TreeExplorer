using System.Threading.Tasks;

namespace TreeExplorer.Abstractions;

/// <summary>
/// Открытие файла программой, назначенной в ОС по умолчанию.
/// </summary>
public interface IFileOpenerService
{
    Task OpenFileWithDefaultProgramAsync(string filePath);
}
