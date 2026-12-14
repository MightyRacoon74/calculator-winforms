using System.Text;

namespace CalculatorWinForms;

/// <summary>
/// Сохранение и загрузка истории вычислений в текстовый файл.
/// </summary>
public static class HistoryStorage
{
    /// <summary>Путь по умолчанию: файл рядом с исполняемым файлом приложения.</summary>
    public static string DefaultPath =>
        Path.Combine(AppContext.BaseDirectory, "calculator_history.txt");

    /// <summary>Сохраняет строки истории в файл (UTF-8).</summary>
    public static void Save(string path, IEnumerable<string> lines)
    {
        string? directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        File.WriteAllLines(path, lines, Encoding.UTF8);
    }

    /// <summary>Загружает строки истории. Если файла нет — возвращает пустой список.</summary>
    public static List<string> Load(string path)
    {
        if (!File.Exists(path))
        {
            return new List<string>();
        }

        return File.ReadAllLines(path, Encoding.UTF8)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .ToList();
    }
}
