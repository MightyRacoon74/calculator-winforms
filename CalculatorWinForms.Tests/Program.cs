using CalculatorWinForms;

namespace CalculatorWinForms.Tests;

/// <summary>
/// Простой консольный прогон проверок вычислительного ядра и файлового хранилища.
/// Не требует внешних тестовых пакетов.
/// </summary>
internal static class Program
{
    private static int _passed;
    private static int _failed;

    [STAThread]
    private static int Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (args.Contains("--form", StringComparer.Ordinal))
        {
            try
            {
                using var form = new Form1();
                IntPtr handle = form.Handle;
                Console.WriteLine($"FORM OK: handle=0x{handle:X}, text={form.Text}, size={form.Size}");
                return 0;
            }
            catch (Exception exception)
            {
                Console.WriteLine("FORM FAIL: " + exception);
                return 1;
            }
        }

        Console.WriteLine("=== Проверка калькулятора ===");

        Test("Сложение: 2 + 3", "2+3=", "5");
        Test("Вычитание: 9 − 4", "9-4=", "5");
        Test("Умножение: 6 × 7", "6*7=", "42");
        Test("Деление: 8 ÷ 2", "8/2=", "4");
        Test("Последовательные операции: 2 + 3 + 4", "2+3+4=", "9");
        Test("Продолжение после «=»: 2 + 3 = × 4", "2+3=*4=", "20");
        Test("Выполнение слева направо: 2 + 3 × 4", "2+3*4=", "20");
        Test("Деление на ноль", "1/0=", "Ошибка: деление на ноль");
        Test("Восстановление после ошибки вводом цифры", "1/0=5", "5");
        Test("Дробные числа: 0,1 + 0,2", "0.1+0.2=", "0.3");
        Test("Защита от второй точки: 1.2.3", "1.2.3", "1.23");
        Test("Смена знака: 5 → −5", "5S", "-5");
        Test("Удаление последней цифры: 123 → 12", "123B", "12");
        Test("Очистка: C", "5C", "0");
        Test("Новый пример после результата: 2 + 3 = 4 + 5", "2+3=4+5=", "9");
        Test("Операция без второго операнда: 5 + =", "5+=", "10");
        Test("Переполнение", "9999999999999999*9999999999999999=", "Переполнение: слишком большое число");

        string? lastExpression = null;
        var engine = new CalculatorEngine();
        Run(engine, "2+3=");
        lastExpression = engine.LastCompletedExpression;
        Check(
            "Строка истории: 2 + 3 = 5",
            lastExpression == "2 + 3 = 5",
            "2 + 3 = 5",
            lastExpression ?? "<null>");

        TestHistoryStorage();

        Console.WriteLine();
        Console.WriteLine($"Пройдено: {_passed}, не пройдено: {_failed}");
        return _failed == 0 ? 0 : 1;
    }

    private static void Test(string name, string keys, string expected)
    {
        var engine = new CalculatorEngine();
        Run(engine, keys);
        Check(name, engine.Display == expected, expected, engine.Display);
    }

    private static void Check(string name, bool condition, string expected, string actual)
    {
        if (condition)
        {
            _passed++;
            Console.WriteLine($"PASS  {name}");
        }
        else
        {
            _failed++;
            Console.WriteLine($"FAIL  {name}: ожидалось «{expected}», получено «{actual}»");
        }
    }

    private static void TestHistoryStorage()
    {
        string path = Path.Combine(Path.GetTempPath(), $"calculator_history_{Guid.NewGuid():N}.txt");
        var lines = new List<string> { "2 + 3 = 5", "10 − 4 = 6", "6 × 7 = 42" };

        try
        {
            HistoryStorage.Save(path, lines);
            List<string> loaded = HistoryStorage.Load(path);
            Check(
                "Сохранение и загрузка истории",
                loaded.SequenceEqual(lines),
                string.Join(" | ", lines),
                string.Join(" | ", loaded));
        }
        finally
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        Check(
            "Загрузка отсутствующего файла",
            HistoryStorage.Load(Path.Combine(Path.GetTempPath(), $"missing_{Guid.NewGuid():N}.txt")).Count == 0,
            "0",
            "не 0");
    }

    private static void Run(CalculatorEngine engine, string keys)
    {
        foreach (char key in keys)
        {
            switch (key)
            {
                case '+':
                    engine.SetOperation(BinaryOperation.Add);
                    break;
                case '-':
                    engine.SetOperation(BinaryOperation.Subtract);
                    break;
                case '*':
                    engine.SetOperation(BinaryOperation.Multiply);
                    break;
                case '/':
                    engine.SetOperation(BinaryOperation.Divide);
                    break;
                case '=':
                    engine.Evaluate();
                    break;
                case 'C':
                    engine.Clear();
                    break;
                case 'S':
                    engine.ToggleSign();
                    break;
                case 'B':
                    engine.Backspace();
                    break;
                case '.':
                    engine.InputDecimalPoint();
                    break;
                default:
                    if (char.IsAsciiDigit(key))
                    {
                        engine.InputDigit(key);
                    }

                    break;
            }
        }
    }
}
