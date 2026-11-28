namespace TreeExplorer.Tests.Helpers;

/// <summary>
/// Временный каталог для тестов; удаляется после завершения теста.
/// </summary>
public sealed class TempDirectory : IDisposable
{
    public string Path { get; }

    public TempDirectory()
    {
        Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "TreeExplorerTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path);
    }

    public string CreateDir(string relativePath)
    {
        var full = System.IO.Path.Combine(Path, relativePath);
        Directory.CreateDirectory(full);
        return full;
    }

    public string CreateFile(string relativePath, bool hidden = false)
    {
        var full = System.IO.Path.Combine(Path, relativePath);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(full)!);
        File.WriteAllText(full, "test");
        if (hidden)
        {
            File.SetAttributes(full, FileAttributes.Hidden);
        }
        return full;
    }

    /// <summary>Тестовая структура, аналогичная каталогу D:\TestData из отчёта.</summary>
    public static TempDirectory CreateTestData()
    {
        var t = new TempDirectory();
        t.CreateDir("Docs");
        t.CreateFile(@"Docs\doc1.txt");
        t.CreateDir("Images");
        t.CreateDir(@"Microsoft Tools\Reports");
        t.CreateFile("readme.txt");
        t.CreateFile("notes.docx");
        t.CreateFile("hidden.txt", hidden: true);
        return t;
    }

    public void Dispose()
    {
        try
        {
            Directory.Delete(Path, recursive: true);
        }
        catch
        {
            // временные файлы не критичны
        }
    }
}
