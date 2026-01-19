using System.IO;
using System.Windows;
using Microsoft.Extensions.Configuration;
using MaterialDesignThemes.Wpf;
using QuestPDF.Infrastructure; // Важно
using MatCount.Services;
using MatCount.Services.Interfaces;
using MatCount.Services.Implementations;
using MatCount.ViewModels;

namespace MatCount
{
    public partial class App : Application
    {
        private void App_OnStartup(object sender, StartupEventArgs e)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration configuration = builder.Build();

            var snackbarMessageQueue = new SnackbarMessageQueue();

            var connectionFactory = new DbConnectionFactory(configuration);
            var dataService = new SqlDataService(connectionFactory);
            var calculationService = new CalculationService(dataService);
            var exportService = new CsvExportService();
            var pdfExportService = new PdfExportService(); 
            var notificationService = new SnackbarNotificationService(snackbarMessageQueue);

            var mainViewModel = new MainViewModel(
                dataService,
                calculationService,
                exportService,
                pdfExportService,
                notificationService,
                snackbarMessageQueue);

            var mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };

            mainWindow.Show();
        }
    }
}