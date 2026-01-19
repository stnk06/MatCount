using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Win32;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;

namespace MatCount.ViewModels
{
    public class MaterialUsageViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly IExportService _exportService;
        private readonly INotificationService _notificationService; // Добавлен сервис уведомлений

        private List<MaterialUsing> _allUsages;
        private ObservableCollection<MaterialUsing> _usages;
        private ObservableCollection<Material> _materials;

        private Material? _selectedMaterial;
        private int _quantity;
        private DateTime _date = DateTime.Today;
        private MaterialUsing? _selectedUsage;
        private string _searchText = string.Empty;

        // Обновленный конструктор принимает 3 параметра
        public MaterialUsageViewModel(IDataService dataService, IExportService exportService, INotificationService notificationService)
        {
            _dataService = dataService;
            _exportService = exportService;
            _notificationService = notificationService;

            _allUsages = new List<MaterialUsing>();
            _usages = new ObservableCollection<MaterialUsing>();
            _materials = new ObservableCollection<Material>();

            LoadDataCommand = new RelayCommand(async _ => await LoadDataAsync());
            AddCommand = new RelayCommand(async _ => await AddAsync(), _ => CanAdd());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedUsage != null);
            ExportCommand = new RelayCommand(async _ => await ExportAsync());

            _ = LoadDataAsync();
        }

        public ObservableCollection<MaterialUsing> Usages { get => _usages; set => Set(ref _usages, value); }
        public ObservableCollection<Material> Materials { get => _materials; set => Set(ref _materials, value); }
        public Material? SelectedMaterial { get => _selectedMaterial; set => Set(ref _selectedMaterial, value); }
        public int Quantity { get => _quantity; set => Set(ref _quantity, value); }
        public DateTime Date { get => _date; set => Set(ref _date, value); }
        public MaterialUsing? SelectedUsage { get => _selectedUsage; set => Set(ref _selectedUsage, value); }
        public string SearchText { get => _searchText; set { if (Set(ref _searchText, value)) ApplyFilters(); } }

        public ICommand LoadDataCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ExportCommand { get; }

        public async Task LoadDataAsync()
        {
            var usagesData = await _dataService.GetMaterialUsagesAsync();
            _allUsages = usagesData.OrderByDescending(u => u.Date).ToList();
            var materialsData = await _dataService.GetMaterialsAsync();
            Materials = new ObservableCollection<Material>(materialsData);
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (string.IsNullOrWhiteSpace(SearchText)) { Usages = new ObservableCollection<MaterialUsing>(_allUsages); return; }
            var filtered = _allUsages.Where(u => u.MaterialName.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            Usages = new ObservableCollection<MaterialUsing>(filtered);
        }

        private async Task ExportAsync()
        {
            var dialog = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = $"Расход_{DateTime.Now:yyyyMMdd}.csv" };
            if (dialog.ShowDialog() == true)
            {
                var columns = new Dictionary<string, Func<MaterialUsing, object?>>
                {
                    { "Дата", x => x.Date.ToShortDateString() },
                    { "Материал", x => x.MaterialName },
                    { "Количество", x => x.Quantity }
                };
                await _exportService.ExportToCsvAsync(Usages, dialog.FileName, columns);
                _notificationService.Show("Журнал расхода успешно экспортирован");
            }
        }

        private bool CanAdd() => SelectedMaterial != null && Quantity > 0;

        private async Task AddAsync()
        {
            if (!CanAdd()) return;
            try
            {
                var usage = new MaterialUsing { MaterialId = SelectedMaterial!.Id, Quantity = Quantity, Date = Date };
                await _dataService.AddMaterialUsageAsync(usage);
                await LoadDataAsync();
                Quantity = 0; SelectedMaterial = null; Date = DateTime.Today;
                _notificationService.Show("Материал списан со склада");
            }
            catch (Exception ex)
            {
                _notificationService.ShowError($"Ошибка списания: {ex.Message}");
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedUsage != null)
            {
                if (System.Windows.MessageBox.Show("Отменить списание? Материал вернется на склад.", "Подтверждение", System.Windows.MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.Yes)
                {
                    try
                    {
                        await _dataService.DeleteMaterialUsageAsync(SelectedUsage.Id);
                        await LoadDataAsync();
                        _notificationService.Show("Списание отменено, остаток восстановлен");
                    }
                    catch (Exception ex)
                    {
                        _notificationService.ShowError($"Ошибка: {ex.Message}");
                    }
                }
            }
        }
    }
}