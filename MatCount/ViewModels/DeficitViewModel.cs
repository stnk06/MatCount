using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Win32;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;

namespace MatCount.ViewModels
{
    public class DeficitViewModel : ViewModelBase
    {
        private readonly ICalculationService _calculationService;
        private readonly IExportService _exportService;
        private readonly INotificationService _notificationService;
        private ObservableCollection<DeficitItem> _deficitItems;
        private bool _isLoading;

        public DeficitViewModel(ICalculationService calculationService, IExportService exportService, INotificationService notificationService)
        {
            _calculationService = calculationService;
            _exportService = exportService;
            _notificationService = notificationService;
            _deficitItems = new ObservableCollection<DeficitItem>();

            CalculateCommand = new RelayCommand(async _ => await CalculateAsync());
            ExportCommand = new RelayCommand(async _ => await ExportAsync(), _ => DeficitItems.Count > 0);

            _ = CalculateAsync();
        }

        public ObservableCollection<DeficitItem> DeficitItems
        {
            get => _deficitItems;
            set => Set(ref _deficitItems, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => Set(ref _isLoading, value);
        }

        public ICommand CalculateCommand { get; }
        public ICommand ExportCommand { get; }

        public async Task CalculateAsync()
        {
            if (IsLoading) return;

            IsLoading = true;
            DeficitItems.Clear(); 

            try
            {
                var result = await _calculationService.CalculateDeficitAsync();
                DeficitItems = new ObservableCollection<DeficitItem>(result);

                if (DeficitItems.Count == 0)
                {
                    _notificationService.ShowWarning("Список пуст. Проверьте, есть ли активные заказы и заполнен ли состав (тех. карта) изделий.");
                }
                else
                {
                    _notificationService.Show("Расчет обновлен");
                }
            }
            catch (Exception ex)
            {
                _notificationService.ShowError($"Ошибка расчета: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task ExportAsync()
        {
            var dialog = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = $"Дефицит_{DateTime.Now:yyyyMMdd}.csv" };
            if (dialog.ShowDialog() == true)
            {
                var columns = new Dictionary<string, Func<DeficitItem, object?>>
                {
                    { "Материал", x => x.MaterialName },
                    { "Ед. изм.", x => x.UnitName },
                    { "Потребность", x => x.RequiredQuantity },
                    { "На складе", x => x.StockQuantity },
                    { "Дефицит", x => x.DeficitQuantity },
                    { "Бюджет", x => x.EstimatedCost }
                };
                await _exportService.ExportToCsvAsync(DeficitItems, dialog.FileName, columns);
                _notificationService.Show("Экспорт выполнен успешно");
            }
        }
    }
}