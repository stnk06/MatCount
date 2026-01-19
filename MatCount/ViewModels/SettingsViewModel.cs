using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;

namespace MatCount.ViewModels
{
    public class SettingsViewModel : ViewModelBase
    {
        private readonly INotificationService _notificationService;
        private string _server = string.Empty;
        private string _database = string.Empty;
        private bool _isTrustedConnection = true;
        private string _userId = string.Empty;
        private string _password = string.Empty;
        private bool _isBusy;

        public SettingsViewModel(INotificationService notificationService)
        {
            _notificationService = notificationService;
            LoadCurrentSettings();

            TestConnectionCommand = new RelayCommand(async _ => await TestConnectionAsync(), _ => !IsBusy);
            SaveCommand = new RelayCommand(async _ => await SaveSettingsAsync(), _ => !IsBusy);
        }

        public string Server { get => _server; set => Set(ref _server, value); }
        public string Database { get => _database; set => Set(ref _database, value); }
        public bool IsTrustedConnection { get => _isTrustedConnection; set { if (Set(ref _isTrustedConnection, value)) OnPropertyChanged(nameof(IsAuthCredentialsVisible)); } }
        public bool IsAuthCredentialsVisible => !IsTrustedConnection;
        public string UserId { get => _userId; set => Set(ref _userId, value); }
        public string Password { get => _password; set => Set(ref _password, value); }
        public bool IsBusy { get => _isBusy; set => Set(ref _isBusy, value); }

        public ICommand TestConnectionCommand { get; }
        public ICommand SaveCommand { get; }

        private void LoadCurrentSettings()
        {
            try
            {
                var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                var config = builder.Build();
                var connectionString = config.GetConnectionString("DefaultConnection");
                if (!string.IsNullOrEmpty(connectionString))
                {
                    var sqlBuilder = new SqlConnectionStringBuilder(connectionString);
                    Server = sqlBuilder.DataSource; Database = sqlBuilder.InitialCatalog;
                    IsTrustedConnection = sqlBuilder.IntegratedSecurity;
                    UserId = sqlBuilder.UserID; Password = sqlBuilder.Password;
                }
            }
            catch (Exception ex) { _notificationService.ShowError($"Ошибка чтения: {ex.Message}"); }
        }

        private string BuildConnectionString()
        {
            var builder = new SqlConnectionStringBuilder { DataSource = Server, InitialCatalog = Database, IntegratedSecurity = IsTrustedConnection, TrustServerCertificate = true };
            if (!IsTrustedConnection) { builder.UserID = UserId; builder.Password = Password; }
            return builder.ConnectionString;
        }

        private async Task TestConnectionAsync()
        {
            IsBusy = true;
            try
            {
                using var connection = new SqlConnection(BuildConnectionString());
                await connection.OpenAsync();
                _notificationService.Show("Подключение установлено успешно!");
            }
            catch (Exception ex) { _notificationService.ShowError($"Ошибка подключения: {ex.Message}"); }
            finally { IsBusy = false; }
        }

        private async Task SaveSettingsAsync()
        {
            IsBusy = true;
            try
            {
                string newConnectionString = BuildConnectionString();
                string configPath = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
                string json = await File.ReadAllTextAsync(configPath);
                var jsonNode = JsonNode.Parse(json);
                if (jsonNode?["ConnectionStrings"] is JsonObject connStrings) connStrings["DefaultConnection"] = newConnectionString;
                var options = new JsonSerializerOptions { WriteIndented = true };
                await File.WriteAllTextAsync(configPath, jsonNode?.ToJsonString(options));

                System.Windows.MessageBox.Show("Настройки сохранены. Приложение будет перезапущено.", "Перезапуск", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                System.Diagnostics.Process.Start(Environment.ProcessPath!);
                System.Windows.Application.Current.Shutdown();
            }
            catch (Exception ex) { _notificationService.ShowError($"Ошибка сохранения: {ex.Message}"); }
            finally { IsBusy = false; }
        }
    }
}