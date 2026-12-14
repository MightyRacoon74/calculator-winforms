namespace CalculatorWinForms;

internal static class Program
{
    /// <summary>
    /// Точка входа приложения. Тема и размер шрифта выбираются на самой форме.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }
}
