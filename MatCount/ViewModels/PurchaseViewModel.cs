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
    public class PurchaseViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly IExportService _exportService;
        private readonly INotificationService _notificationService; // Добавлен сервис уведомлений

        private List<PurchaseOffer> _allOffers;
        private List<Purchase> _allPurchases;

        private ObservableCollection<PurchaseOffer> _offers;
        private ObservableCollection<Purchase> _purchases;

        private ObservableCollection<Material> _materials;
        private ObservableCollection<Supplier> _suppliers;
        private ObservableCollection<Unit> _units;

        private PurchaseOffer? _selectedOffer;
        private Material? _selectedMaterial;
        private Supplier? _selectedSupplier;
        private Unit? _selectedUnit;
        private decimal _cost;

        private string _searchText = string.Empty;
        private Material? _selectedMaterialFilter;
        private Supplier? _selectedSupplierFilter;

        // Обновленный конструктор принимает 3 параметра
        public PurchaseViewModel(IDataService dataService, IExportService exportService, INotificationService notificationService)
        {
            _dataService = dataService;
            _exportService = exportService;
            _notificationService = notificationService;

            _allOffers = new List<PurchaseOffer>();
            _allPurchases = new List<Purchase>();
            _offers = new ObservableCollection<PurchaseOffer>();
            _purchases = new ObservableCollection<Purchase>();

            _materials = new ObservableCollection<Material>();
            _suppliers = new ObservableCollection<Supplier>();
            _units = new ObservableCollection<Unit>();

            LoadDataCommand = new RelayCommand(async _ => await LoadDataAsync());
            AddOfferCommand = new RelayCommand(async _ => await AddOfferAsync(), _ => CanAddOffer());
            DeleteOfferCommand = new RelayCommand(async _ => await DeleteOfferAsync(), _ => SelectedOffer != null);
            ResetFiltersCommand = new RelayCommand(_ => ResetFilters());
            ExportOffersCommand = new RelayCommand(async _ => await ExportOffersAsync());
            ExportPurchasesCommand = new RelayCommand(async _ => await ExportPurchasesAsync());

            _ = LoadDataAsync();
        }

        public ObservableCollection<PurchaseOffer> Offers { get => _offers; set => Set(ref _offers, value); }
        public ObservableCollection<Purchase> Purchases { get => _purchases; set => Set(ref _purchases, value); }
        public ObservableCollection<Material> Materials { get => _materials; set => Set(ref _materials, value); }
        public ObservableCollection<Supplier> Suppliers { get => _suppliers; set => Set(ref _suppliers, value); }
        public ObservableCollection<Unit> Units { get => _units; set => Set(ref _units, value); }

        public PurchaseOffer? SelectedOffer { get => _selectedOffer; set => Set(ref _selectedOffer, value); }
        public Material? SelectedMaterial { get => _selectedMaterial; set => Set(ref _selectedMaterial, value); }
        public Supplier? SelectedSupplier { get => _selectedSupplier; set => Set(ref _selectedSupplier, value); }
        public Unit? SelectedUnit { get => _selectedUnit; set => Set(ref _selectedUnit, value); }
        public decimal Cost { get => _cost; set => Set(ref _cost, value); }

        public string SearchText { get => _searchText; set => Set(ref _searchText, value); }
        public Material? SelectedMaterialFilter { get => _selectedMaterialFilter; set { if (Set(ref _selectedMaterialFilter, value)) ApplyFilters(); } }
        public Supplier? SelectedSupplierFilter { get => _selectedSupplierFilter; set { if (Set(ref _selectedSupplierFilter, value)) ApplyFilters(); } }

        public ICommand LoadDataCommand { get; }
        public ICommand AddOfferCommand { get; }
        public ICommand DeleteOfferCommand { get; }
        public ICommand ResetFiltersCommand { get; }
        public ICommand ExportOffersCommand { get; }
        public ICommand ExportPurchasesCommand { get; }

        public async Task LoadDataAsync()
        {
            var offersData = await _dataService.GetPurchaseOffersAsync();
            _allOffers = offersData.ToList();
            var purchasesData = await _dataService.GetPurchasesAsync();
            _allPurchases = purchasesData.ToList();
            var mats = await _dataService.GetMaterialsAsync();
            Materials = new ObservableCollection<Material>(mats);
            var sups = await _dataService.GetSuppliersAsync();
            Suppliers = new ObservableCollection<Supplier>(sups);
            var units = await _dataService.GetUnitsAsync();
            Units = new ObservableCollection<Unit>(units);
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var offersQuery = _allOffers.AsEnumerable();
            var purchasesQuery = _allPurchases.AsEnumerable();

            if (SelectedMaterialFilter != null)
            {
                offersQuery = offersQuery.Where(o => o.MaterialId == SelectedMaterialFilter.Id);
                purchasesQuery = purchasesQuery.Where(p => p.MaterialId == SelectedMaterialFilter.Id);
            }

            if (SelectedSupplierFilter != null)
            {
                offersQuery = offersQuery.Where(o => o.SupplierId == SelectedSupplierFilter.Id);
                purchasesQuery = purchasesQuery.Where(p => p.SupplierId == SelectedSupplierFilter.Id);
            }

            Offers = new ObservableCollection<PurchaseOffer>(offersQuery);
            Purchases = new ObservableCollection<Purchase>(purchasesQuery);
        }

        private void ResetFilters()
        {
            SelectedMaterialFilter = null;
            SelectedSupplierFilter = null;
        }

        private async Task ExportOffersAsync()
        {
            var dialog = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = $"Прайс_{DateTime.Now:yyyyMMdd}.csv" };
            if (dialog.ShowDialog() == true)
            {
                var columns = new Dictionary<string, Func<PurchaseOffer, object?>>
                {
                    { "Материал", x => x.MaterialName },
                    { "Поставщик", x => x.SupplierName },
                    { "Цена", x => x.Cost },
                    { "Ед. изм.", x => x.UnitName },
                    { "Примечание", x => x.Note }
                };
                await _exportService.ExportToCsvAsync(Offers, dialog.FileName, columns);
                _notificationService.Show("Прайс-лист успешно экспортирован");
            }
        }

        private async Task ExportPurchasesAsync()
        {
            var dialog = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = $"Закупки_{DateTime.Now:yyyyMMdd}.csv" };
            if (dialog.ShowDialog() == true)
            {
                var columns = new Dictionary<string, Func<Purchase, object?>>
                {
                    { "Дата", x => x.Date?.ToShortDateString() },
                    { "Материал", x => x.MaterialName },
                    { "Поставщик", x => x.SupplierName },
                    { "Количество", x => x.Quantity },
                    { "Сумма", x => x.Cost }
                };
                await _exportService.ExportToCsvAsync(Purchases, dialog.FileName, columns);
                _notificationService.Show("История закупок успешно экспортирована");
            }
        }

        private bool CanAddOffer() => SelectedMaterial != null && SelectedSupplier != null && SelectedUnit != null && Cost > 0;

        private async Task AddOfferAsync()
        {
            if (!CanAddOffer()) return;
            try
            {
                var offer = new PurchaseOffer { MaterialId = SelectedMaterial!.Id, SupplierId = SelectedSupplier!.Id, UnitId = SelectedUnit!.Id, Cost = Cost };
                await _dataService.AddPurchaseOfferAsync(offer);
                await LoadDataAsync();
                Cost = 0; SelectedMaterial = null; SelectedSupplier = null; SelectedUnit = null;
                _notificationService.Show("Предложение добавлена в прайс");
            }
            catch (Exception ex)
            {
                _notificationService.ShowError($"Ошибка: {ex.Message}");
            }
        }

        private async Task DeleteOfferAsync()
        {
            if (SelectedOffer != null)
            {
                try
                {
                    await _dataService.DeletePurchaseOfferAsync(SelectedOffer.Id);
                    await LoadDataAsync();
                    _notificationService.Show("Предложение удалено");
                }
                catch (Exception ex)
                {
                    _notificationService.ShowError($"Ошибка удаления: {ex.Message}");
                }
            }
        }
    }
}