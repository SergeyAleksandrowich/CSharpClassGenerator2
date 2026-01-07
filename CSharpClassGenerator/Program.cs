using System;
using System.Windows.Forms;

namespace CSharpClassGenerator
{
    /// <summary>
    /// Точка входа в приложение.
    /// Запускает главную форму MainForm.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread] // Обязательно для Windows Forms
        static void Main()
        {
            // Включаем визуальные стили Windows
            Application.EnableVisualStyles();
            // Устанавливаем совместимость рендеринга текста
            Application.SetCompatibleTextRenderingDefault(false);

            // Запускаем главную форму
            Application.Run(new MainForm());
        }
    }
}
