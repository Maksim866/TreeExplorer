using TreeExplorer.Abstractions;
using TreeExplorer.Models;

namespace TreeExplorer.Tests.Fakes;

/// <summary>
/// Заглушка поиска. Можно задать результат, исключение и «ворота» (Gate),
/// чтобы приостановить поиск и проверить блокировку повторного запуска.
/// </summary>
public sealed class FakeFileSearchService : IFileSearchService
{
    public List<(string Path, string Query)> Calls { get; } = new();
    public FileSystemNode? Result { get; set; }
    public Exception? ExceptionToThrow { get; set; }
    public TaskCompletionSource<bool>? Gate { get; set; }

    public async Task<FileSystemNode?> SearchFirstLevelAsync(string targetPath, string query)
    {
        Calls.Add((targetPath, query));

        if (Gate != null)
        {
            await Gate.Task;
        }

        if (ExceptionToThrow != null)
        {
            throw ExceptionToThrow;
        }

        return Result;
    }
}
