using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;

namespace MatCount.ViewModels
{
    public class DictionaryViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly INotificationService _notificationService;

        private ObservableCollection<Category> _categories;
        private ObservableCollection<Unit> _units;
        private ObservableCollection<Color> _colors;
        private ObservableCollection<MarketPlace> _marketPlaces;

        private Category? _selectedCategory;
        private Unit? _selectedUnit;
        private Color? _selectedColor;
        private MarketPlace? _selectedMarketPlace;

        private string _categoryName = string.Empty;
        private string _unitName = string.Empty;
        private string _colorName = string.Empty;
        private string _marketPlaceName = string.Empty;

        public DictionaryViewModel(IDataService dataService, INotificationService notificationService)
        {
            _dataService = dataService;
            _notificationService = notificationService;
            _categories = new ObservableCollection<Category>();
            _units = new ObservableCollection<Unit>();
            _colors = new ObservableCollection<Color>();
            _marketPlaces = new ObservableCollection<MarketPlace>();

            LoadDataCommand = new RelayCommand(async _ => await LoadDataAsync());
            AddCategoryCommand = new RelayCommand(async _ => await AddCategoryAsync(), _ => !string.IsNullOrWhiteSpace(CategoryName));
            DeleteCategoryCommand = new RelayCommand(async _ => await DeleteCategoryAsync(), _ => SelectedCategory != null);
            AddUnitCommand = new RelayCommand(async _ => await AddUnitAsync(), _ => !string.IsNullOrWhiteSpace(UnitName));
            DeleteUnitCommand = new RelayCommand(async _ => await DeleteUnitAsync(), _ => SelectedUnit != null);
            AddColorCommand = new RelayCommand(async _ => await AddColorAsync(), _ => !string.IsNullOrWhiteSpace(ColorName));
            DeleteColorCommand = new RelayCommand(async _ => await DeleteColorAsync(), _ => SelectedColor != null);
            AddMarketPlaceCommand = new RelayCommand(async _ => await AddMarketPlaceAsync(), _ => !string.IsNullOrWhiteSpace(MarketPlaceName));
            DeleteMarketPlaceCommand = new RelayCommand(async _ => await DeleteMarketPlaceAsync(), _ => SelectedMarketPlace != null);

            _ = LoadDataAsync();
        }

        public ObservableCollection<Category> Categories { get => _categories; set => Set(ref _categories, value); }
        public ObservableCollection<Unit> Units { get => _units; set => Set(ref _units, value); }
        public ObservableCollection<Color> Colors { get => _colors; set => Set(ref _colors, value); }
        public ObservableCollection<MarketPlace> MarketPlaces { get => _marketPlaces; set => Set(ref _marketPlaces, value); }

        public Category? SelectedCategory { get => _selectedCategory; set => Set(ref _selectedCategory, value); }
        public Unit? SelectedUnit { get => _selectedUnit; set => Set(ref _selectedUnit, value); }
        public Color? SelectedColor { get => _selectedColor; set => Set(ref _selectedColor, value); }
        public MarketPlace? SelectedMarketPlace { get => _selectedMarketPlace; set => Set(ref _selectedMarketPlace, value); }

        public string CategoryName { get => _categoryName; set => Set(ref _categoryName, value); }
        public string UnitName { get => _unitName; set => Set(ref _unitName, value); }
        public string ColorName { get => _colorName; set => Set(ref _colorName, value); }
        public string MarketPlaceName { get => _marketPlaceName; set => Set(ref _marketPlaceName, value); }

        public ICommand LoadDataCommand { get; }
        public ICommand AddCategoryCommand { get; }
        public ICommand DeleteCategoryCommand { get; }
        public ICommand AddUnitCommand { get; }
        public ICommand DeleteUnitCommand { get; }
        public ICommand AddColorCommand { get; }
        public ICommand DeleteColorCommand { get; }
        public ICommand AddMarketPlaceCommand { get; }
        public ICommand DeleteMarketPlaceCommand { get; }

        public async Task LoadDataAsync()
        {
            var cats = await _dataService.GetCategoriesAsync();
            Categories = new ObservableCollection<Category>(cats);
            var units = await _dataService.GetUnitsAsync();
            Units = new ObservableCollection<Unit>(units);
            var colors = await _dataService.GetColorsAsync();
            Colors = new ObservableCollection<Color>(colors);
            var markets = await _dataService.GetMarketPlacesAsync();
            MarketPlaces = new ObservableCollection<MarketPlace>(markets);
        }

        private bool ConfirmDelete() => System.Windows.MessageBox.Show("Удалить запись?", "Подтверждение", System.Windows.MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.Yes;

        private async Task AddCategoryAsync()
        {
            try { await _dataService.AddCategoryAsync(new Category { Name = CategoryName }); CategoryName = ""; await LoadDataAsync(); _notificationService.Show("Категория добавлена"); }
            catch (Exception ex) { _notificationService.ShowError(ex.Message); }
        }
        private async Task DeleteCategoryAsync()
        {
            if (SelectedCategory != null && ConfirmDelete())
            {
                try { await _dataService.DeleteCategoryAsync(SelectedCategory.Id); await LoadDataAsync(); _notificationService.Show("Категория удалена"); }
                catch (SqlException ex) when (ex.Number == 547) { _notificationService.ShowWarning("Невозможно удалить: используется"); }
                catch (Exception ex) { _notificationService.ShowError(ex.Message); }
            }
        }

        private async Task AddUnitAsync()
        {
            try { await _dataService.AddUnitAsync(new Unit { Name = UnitName }); UnitName = ""; await LoadDataAsync(); _notificationService.Show("Единица добавлена"); }
            catch (Exception ex) { _notificationService.ShowError(ex.Message); }
        }
        private async Task DeleteUnitAsync()
        {
            if (SelectedUnit != null && ConfirmDelete())
            {
                try { await _dataService.DeleteUnitAsync(SelectedUnit.Id); await LoadDataAsync(); _notificationService.Show("Единица удалена"); }
                catch (SqlException ex) when (ex.Number == 547) { _notificationService.ShowWarning("Невозможно удалить: используется"); }
                catch (Exception ex) { _notificationService.ShowError(ex.Message); }
            }
        }

        private async Task AddColorAsync()
        {
            if (ColorName.Length <= 1) { _notificationService.ShowWarning("Имя слишком короткое"); return; }
            try { await _dataService.AddColorAsync(new Color { Name = ColorName }); ColorName = ""; await LoadDataAsync(); _notificationService.Show("Цвет добавлен"); }
            catch (Exception ex) { _notificationService.ShowError(ex.Message); }
        }
        private async Task DeleteColorAsync()
        {
            if (SelectedColor != null && ConfirmDelete())
            {
                try { await _dataService.DeleteColorAsync(SelectedColor.Id); await LoadDataAsync(); _notificationService.Show("Цвет удален"); }
                catch (SqlException ex) when (ex.Number == 547) { _notificationService.ShowWarning("Невозможно удалить: используется"); }
                catch (Exception ex) { _notificationService.ShowError(ex.Message); }
            }
        }

        private async Task AddMarketPlaceAsync()
        {
            if (MarketPlaceName.Length <= 2) { _notificationService.ShowWarning("Имя слишком короткое"); return; }
            try { await _dataService.AddMarketPlaceAsync(new MarketPlace { Name = MarketPlaceName }); MarketPlaceName = ""; await LoadDataAsync(); _notificationService.Show("Маркетплейс добавлен"); }
            catch (Exception ex) { _notificationService.ShowError(ex.Message); }
        }
        private async Task DeleteMarketPlaceAsync()
        {
            if (SelectedMarketPlace != null && ConfirmDelete())
            {
                try { await _dataService.DeleteMarketPlaceAsync(SelectedMarketPlace.Id); await LoadDataAsync(); _notificationService.Show("Маркетплейс удален"); }
                catch (SqlException ex) when (ex.Number == 547) { _notificationService.ShowWarning("Невозможно удалить: используется"); }
                catch (Exception ex) { _notificationService.ShowError(ex.Message); }
            }
        }
    }
}