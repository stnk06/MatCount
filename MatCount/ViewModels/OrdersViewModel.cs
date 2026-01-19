using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;
using MatCount.Views.Windows;

namespace MatCount.ViewModels
{
    public class OrdersViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly IExportService _exportService;
        private readonly INotificationService _notificationService;

        private List<Order> _allOrders;
        private ObservableCollection<Order> _orders;
        private Order? _selectedOrder;
        private ObservableCollection<MarketPlace> _marketPlaces;
        private MarketPlace? _selectedMarketPlaceFilter;
        private DateTime? _selectedDateFilter;
        private int _selectedStatusIndex = 0; // 0=Все, 1=Активные, 2=Выполненные, 3=Отмененные

        public OrdersViewModel(IDataService dataService, IExportService exportService, INotificationService notificationService)
        {
            _dataService = dataService;
            _exportService = exportService;
            _notificationService = notificationService;
            _allOrders = new List<Order>();
            _orders = new ObservableCollection<Order>();
            _marketPlaces = new ObservableCollection<MarketPlace>();

            LoadDataCommand = new RelayCommand(async _ => await LoadDataAsync());
            OpenPositionsCommand = new RelayCommand(OpenPositions, _ => SelectedOrder != null);
            AddOrderCommand = new RelayCommand(AddOrder);
            CompleteOrderCommand = new RelayCommand(async _ => await CompleteOrderAsync(), _ => CanChangeStatus());
            CancelOrderCommand = new RelayCommand(async _ => await CancelOrderAsync(), _ => CanChangeStatus());
            ResetFiltersCommand = new RelayCommand(_ => ResetFilters());
            ExportCommand = new RelayCommand(async _ => await ExportAsync());

            _ = LoadDataAsync();
        }

        public ObservableCollection<Order> Orders { get => _orders; set => Set(ref _orders, value); }
        public Order? SelectedOrder { get => _selectedOrder; set => Set(ref _selectedOrder, value); }
        public ObservableCollection<MarketPlace> MarketPlaces { get => _marketPlaces; set => Set(ref _marketPlaces, value); }

        public MarketPlace? SelectedMarketPlaceFilter { get => _selectedMarketPlaceFilter; set { if (Set(ref _selectedMarketPlaceFilter, value)) ApplyFilters(); } }
        public DateTime? SelectedDateFilter { get => _selectedDateFilter; set { if (Set(ref _selectedDateFilter, value)) ApplyFilters(); } }
        public int SelectedStatusIndex
        {
            get => _selectedStatusIndex;
            set { if (Set(ref _selectedStatusIndex, value)) ApplyFilters(); }
        }

        public ICommand LoadDataCommand { get; }
        public ICommand OpenPositionsCommand { get; }
        public ICommand AddOrderCommand { get; }
        public ICommand CompleteOrderCommand { get; }
        public ICommand CancelOrderCommand { get; }
        public ICommand ResetFiltersCommand { get; }
        public ICommand ExportCommand { get; }

        public async Task LoadDataAsync()
        {
            var data = await _dataService.GetOrdersAsync();
            _allOrders = data.OrderByDescending(o => o.Date).ToList();
            var mps = await _dataService.GetMarketPlacesAsync();
            MarketPlaces = new ObservableCollection<MarketPlace>(mps);
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var query = _allOrders.AsEnumerable();
            if (SelectedDateFilter.HasValue) query = query.Where(o => o.Date.Date == SelectedDateFilter.Value.Date);
            if (SelectedMarketPlaceFilter != null) query = query.Where(o => o.MarketPlaceId == SelectedMarketPlaceFilter.Id);

            // Логика фильтрации статусов
            switch (SelectedStatusIndex)
            {
                case 1: // Активные
                    query = query.Where(o => !o.Execution && !o.IsCancelled);
                    break;
                case 2: // Выполненные
                    query = query.Where(o => o.Execution);
                    break;
                case 3: // Отмененные
                    query = query.Where(o => o.IsCancelled);
                    break;
            }

            Orders = new ObservableCollection<Order>(query);
        }

        private void ResetFilters()
        {
            SelectedDateFilter = null;
            SelectedMarketPlaceFilter = null;
            SelectedStatusIndex = 0;
        }

        private async Task ExportAsync()
        {
            var dialog = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = $"Заказы_{DateTime.Now:yyyyMMdd}.csv" };
            if (dialog.ShowDialog() == true)
            {
                var columns = new Dictionary<string, Func<Order, object?>>
                {
                    { "Код", x => x.Code },
                    { "Дата", x => x.Date.ToShortDateString() },
                    { "Маркетплейс", x => x.MarketPlaceName },
                    { "Статус", x => x.IsCancelled ? "Отменен" : (x.Execution ? "Выполнен" : "Активен") }
                };
                await _exportService.ExportToCsvAsync(Orders, dialog.FileName, columns);
                _notificationService.Show("Экспорт выполнен");
            }
        }

        private void OpenPositions(object? parameter)
        {
            if (SelectedOrder == null) return;
            var vm = new OrderPositionsViewModel(_dataService, SelectedOrder);
            var window = new OrderPositionsWindow { DataContext = vm, Owner = System.Windows.Application.Current.MainWindow };
            window.ShowDialog();
        }

        private async void AddOrder(object? parameter)
        {
            var vm = new AddOrderViewModel(_dataService);
            var window = new AddOrderWindow { DataContext = vm, Owner = System.Windows.Application.Current.MainWindow };
            if (window.ShowDialog() == true)
            {
                await LoadDataAsync();
                _notificationService.Show("Новый заказ создан");
            }
        }

        private bool CanChangeStatus() => SelectedOrder != null && !SelectedOrder.Execution && !SelectedOrder.IsCancelled;

        private async Task CompleteOrderAsync()
        {
            if (SelectedOrder == null) return;
            if (System.Windows.MessageBox.Show($"Завершить заказ №{SelectedOrder.Code}?", "Подтверждение", System.Windows.MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    await _dataService.CompleteOrderAsync(SelectedOrder.Code);
                    await LoadDataAsync();
                    _notificationService.Show("Заказ выполнен");
                }
                catch (Exception ex) { _notificationService.ShowError($"Ошибка: {ex.Message}"); }
            }
        }

        private async Task CancelOrderAsync()
        {
            if (SelectedOrder == null) return;
            if (System.Windows.MessageBox.Show($"Вы действительно хотите ОТМЕНИТЬ заказ №{SelectedOrder.Code}?", "Отмена заказа", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning) == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    await _dataService.CancelOrderAsync(SelectedOrder.Code);
                    await LoadDataAsync();
                    _notificationService.Show("Заказ отменен");
                }
                catch (Exception ex) { _notificationService.ShowError($"Ошибка: {ex.Message}"); }
            }
        }
    }
}