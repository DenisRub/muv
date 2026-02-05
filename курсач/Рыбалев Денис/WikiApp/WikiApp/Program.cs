using System;
using System.Windows.Forms;
using WikiApp.Forms;

namespace WikiApp
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Включаем визуальные стили для приложения
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Обработка необработанных исключений
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (sender, e) =>
            {
                MessageBox.Show($"Произошла непредвиденная ошибка:\n{e.Exception.Message}\n\nStack trace:\n{e.Exception.StackTrace}",
                    "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                Exception ex = e.ExceptionObject as Exception;
                MessageBox.Show($"Произошла критическая ошибка приложения:\n{ex?.Message}\n\nStack trace:\n{ex?.StackTrace}",
                    "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            try
            {
                // Запускаем приложение с формы логина
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска приложения: {ex.Message}\n\nStack trace:\n{ex.StackTrace}",
                    "Ошибка запуска", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}