using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Win32;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;
using MatCount.Views.Windows;

namespace MatCount.ViewModels
{
    public class ProductsViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly IExportService _exportService;
        private readonly INotificationService _notificationService;

        private List<Product> _allProducts;
        private ObservableCollection<Product> _products;
        private Product? _selectedProduct;
        private ObservableCollection<Category> _filterCategories;
        private ObservableCollection<Color> _filterColors;
        private Category? _selectedCategoryFilter;
        private Color? _selectedColorFilter;
        private string _searchText = string.Empty;

        public ProductsViewModel(IDataService dataService, IExportService exportService, INotificationService notificationService)
        {
            _dataService = dataService;
            _exportService = exportService;
            _notificationService = notificationService;
            _allProducts = new List<Product>();
            _products = new ObservableCollection<Product>();
            _filterCategories = new ObservableCollection<Category>();
            _filterColors = new ObservableCollection<Color>();

            LoadDataCommand = new RelayCommand(async _ => await LoadDataAsync());
            AddProductCommand = new RelayCommand(OpenAddProductWindow);
            EditCommand = new RelayCommand(OpenEditProductWindow, _ => SelectedProduct != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedProduct != null);
            OpenIngredientsCommand = new RelayCommand(OpenIngredients, _ => SelectedProduct != null);
            ResetFiltersCommand = new RelayCommand(_ => ResetFilters());
            ExportCommand = new RelayCommand(async _ => await ExportAsync());

            _ = LoadDataAsync();
        }

        public ObservableCollection<Product> Products { get => _products; set => Set(ref _products, value); }
        public Product? SelectedProduct { get => _selectedProduct; set => Set(ref _selectedProduct, value); }
        public string SearchText { get => _searchText; set => Set(ref _searchText, value); }
        public ObservableCollection<Category> FilterCategories { get => _filterCategories; set => Set(ref _filterCategories, value); }
        public ObservableCollection<Color> FilterColors { get => _filterColors; set => Set(ref _filterColors, value); }

        public Category? SelectedCategoryFilter
        {
            get => _selectedCategoryFilter;
            set { if (Set(ref _selectedCategoryFilter, value)) ApplyFilters(); }
        }

        public Color? SelectedColorFilter
        {
            get => _selectedColorFilter;
            set { if (Set(ref _selectedColorFilter, value)) ApplyFilters(); }
        }

        public ICommand LoadDataCommand { get; }
        public ICommand AddProductCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand OpenIngredientsCommand { get; }
        public ICommand ResetFiltersCommand { get; }
        public ICommand ExportCommand { get; }

        public async Task LoadDataAsync()
        {
            var data = await _dataService.GetProductsAsync();
            _allProducts = data.OrderBy(p => p.Name).ToList();
            var cats = await _dataService.GetCategoriesAsync();
            FilterCategories = new ObservableCollection<Category>(cats);
            var cols = await _dataService.GetColorsAsync();
            FilterColors = new ObservableCollection<Color>(cols);
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var query = _allProducts.AsEnumerable();
            if (SelectedCategoryFilter != null) query = query.Where(p => p.CategoryId == SelectedCategoryFilter.Id);
            if (SelectedColorFilter != null) query = query.Where(p => p.ColorId == SelectedColorFilter.Id);
            Products = new ObservableCollection<Product>(query);
        }

        private void ResetFilters()
        {
            SelectedCategoryFilter = null;
            SelectedColorFilter = null;
        }

        private async Task ExportAsync()
        {
            var dialog = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = $"Продукция_{DateTime.Now:yyyyMMdd}.csv" };
            if (dialog.ShowDialog() == true)
            {
                var columns = new Dictionary<string, Func<Product, object?>>
                {
                    { "ID", x => x.Id },
                    { "Артикул", x => x.Article },
                    { "Наименование", x => x.Name },
                    { "Категория", x => x.CategoryName },
                    { "Цвет", x => x.ColorName }
                };
                await _exportService.ExportToCsvAsync(Products, dialog.FileName, columns);
                _notificationService.Show("Экспорт выполнен");
            }
        }

        private async void OpenAddProductWindow(object? parameter)
        {
            var vm = new AddProductViewModel(_dataService, null);
            var window = new AddProductWindow { DataContext = vm, Owner = System.Windows.Application.Current.MainWindow };
            if (window.ShowDialog() == true)
            {
                await LoadDataAsync();
                _notificationService.Show("Изделие создано");
            }
        }

        private async void OpenEditProductWindow(object? parameter)
        {
            if (SelectedProduct == null) return;
            var vm = new AddProductViewModel(_dataService, SelectedProduct);
            var window = new AddProductWindow { DataContext = vm, Owner = System.Windows.Application.Current.MainWindow };
            if (window.ShowDialog() == true)
            {
                await LoadDataAsync();
                _notificationService.Show("Изделие обновлено");
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedProduct != null && System.Windows.MessageBox.Show("Удалить изделие?", "Подтверждение", System.Windows.MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    await _dataService.DeleteProductAsync(SelectedProduct.Id);
                    await LoadDataAsync();
                    _notificationService.Show("Изделие удалено");
                }
                catch (SqlException ex) when (ex.Number == 547) { _notificationService.ShowWarning("Невозможно удалить: изделие используется"); }
                catch (Exception ex) { _notificationService.ShowError($"Ошибка: {ex.Message}"); }
            }
        }

        private void OpenIngredients(object? parameter)
        {
            if (SelectedProduct == null) return;
            var vm = new ProductIngredientsViewModel(_dataService, SelectedProduct);
            var window = new ProductIngredientsWindow { DataContext = vm, Owner = System.Windows.Application.Current.MainWindow };
            window.ShowDialog();
        }
    }
}