using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using NewsReaderApp.Models;
using NewsReaderApp.Views;

namespace NewsReaderApp
{
    public partial class App : Application
    {
        public static IConfigurationRoot Configuration { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Глобальный перехват ошибок
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            // Загрузка конфигурации из appsettings.json
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            Configuration = builder.Build();

            // Показать окно входа
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"Ошибка: {e.Exception.Message}\n\n{e.Exception.StackTrace}",
                            "Необработанная ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var ex = e.ExceptionObject as Exception;
            MessageBox.Show($"Критическая ошибка: {ex?.Message}\n\n{ex?.StackTrace}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        // Статический метод для получения DbContextOptions
        public static DbContextOptions<AppDbContext> GetDbContextOptions()
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            // Прямая строка подключения (замените на ваш сервер)
            optionsBuilder.UseSqlServer("Server=DESKTOP-NO66FK8\\SQLEXPRESS;Database=NewsAggregatorSimple;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True;");
            return optionsBuilder.Options;
        }
    }
}