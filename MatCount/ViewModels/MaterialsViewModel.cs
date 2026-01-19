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

namespace MatCount.ViewModels
{
    public class MaterialsViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly IExportService _exportService;
        private readonly INotificationService _notificationService;

        private List<Material> _allMaterials;

        private ObservableCollection<Material> _materials;
        private ObservableCollection<Unit> _units;

        private Material? _selectedMaterial;
        private string _searchText = string.Empty;

        private bool _isEditMode;
        private int? _editingId;

        private string _name = string.Empty;
        private int _quantity;
        private string? _description;
        private Unit? _selectedUnitForm;

        public MaterialsViewModel(IDataService dataService, IExportService exportService, INotificationService notificationService)
        {
            _dataService = dataService;
            _exportService = exportService;
            _notificationService = notificationService;

            _allMaterials = new List<Material>();
            _materials = new ObservableCollection<Material>();
            _units = new ObservableCollection<Unit>();

            LoadDataCommand = new RelayCommand(async _ => await LoadDataAsync());

            SaveCommand = new RelayCommand(async _ => await SaveAsync(), _ => CanSave());

            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedMaterial != null);
            EditCommand = new RelayCommand(StartEdit, _ => SelectedMaterial != null);
            CancelEditCommand = new RelayCommand(_ => ResetForm());
            ExportCommand = new RelayCommand(async _ => await ExportAsync());

            _ = LoadDataAsync();
        }

        public string PanelTitle => IsEditMode ? "Редактирование" : "Новый материал";
        public string SaveButtonText => IsEditMode ? "Сохранить" : "Добавить";

        public bool IsEditMode
        {
            get => _isEditMode;
            set
            {
                if (Set(ref _isEditMode, value))
                {
                    OnPropertyChanged(nameof(PanelTitle));
                    OnPropertyChanged(nameof(SaveButtonText));
                }
            }
        }

        public ObservableCollection<Material> Materials { get => _materials; set => Set(ref _materials, value); }
        public ObservableCollection<Unit> Units { get => _units; set => Set(ref _units, value); }
        public Material? SelectedMaterial { get => _selectedMaterial; set => Set(ref _selectedMaterial, value); }

        public string SearchText
        {
            get => _searchText;
            set { if (Set(ref _searchText, value)) ApplyFilters(); }
        }
        public string Name { get => _name; set => Set(ref _name, value); }
        public int Quantity { get => _quantity; set => Set(ref _quantity, value); }
        public string? Description { get => _description; set => Set(ref _description, value); }
        public Unit? SelectedUnitForm { get => _selectedUnitForm; set => Set(ref _selectedUnitForm, value); }

        public ICommand LoadDataCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand ExportCommand { get; }

        public async Task LoadDataAsync()
        {
            var data = await _dataService.GetMaterialsAsync();
            _allMaterials = data.OrderBy(m => m.Name).ToList();

            var unitsData = await _dataService.GetUnitsAsync();
            Units = new ObservableCollection<Unit>(unitsData);

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                Materials = new ObservableCollection<Material>(_allMaterials);
                return;
            }

            var filtered = _allMaterials.Where(m =>
                m.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (m.Description != null && m.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            );

            Materials = new ObservableCollection<Material>(filtered);
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(Name) && SelectedUnitForm != null;
        }

        private void StartEdit(object? parameter)
        {
            if (SelectedMaterial == null) return;

            Name = SelectedMaterial.Name;
            Quantity = SelectedMaterial.Quantity;
            Description = SelectedMaterial.Description;
            SelectedUnitForm = Units.FirstOrDefault(u => u.Id == SelectedMaterial.UnitId);

            _editingId = SelectedMaterial.Id;
            IsEditMode = true;
        }

        private void ResetForm()
        {
            Name = string.Empty;
            Quantity = 0;
            Description = null;
            SelectedUnitForm = null;

            _editingId = null;
            IsEditMode = false;
            SelectedMaterial = null;
        }

        private async Task SaveAsync()
        {
            if (Name.Length < 2)
            {
                _notificationService.ShowWarning("Название материала должно быть не короче 2 символов.");
                return;
            }

            try
            {
                var material = new Material
                {
                    Name = Name,
                    Quantity = Quantity,
                    Description = Description,
                    UnitId = SelectedUnitForm!.Id
                };

                if (IsEditMode && _editingId.HasValue)
                {
                    material.Id = _editingId.Value;
                    await _dataService.UpdateMaterialAsync(material);
                    _notificationService.Show("Материал обновлен");
                }
                else
                {
                    await _dataService.AddMaterialAsync(material);
                    _notificationService.Show("Материал добавлен");
                }

                await LoadDataAsync();
                ResetForm();
            }
            catch (Exception ex)
            {
                _notificationService.ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private async Task DeleteAsync()
        {
            if (SelectedMaterial != null)
            {
                if (System.Windows.MessageBox.Show($"Удалить материал '{SelectedMaterial.Name}'?", "Подтверждение", System.Windows.MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.Yes)
                {
                    try
                    {
                        await _dataService.DeleteMaterialAsync(SelectedMaterial.Id);

                        if (IsEditMode && _editingId == SelectedMaterial.Id) ResetForm();

                        await LoadDataAsync();
                        _notificationService.Show("Материал удален");
                    }
                    catch (SqlException ex) when (ex.Number == 547)
                    {
                        _notificationService.ShowWarning("Невозможно удалить: материал используется в других записях");
                    }
                    catch (Exception ex)
                    {
                        _notificationService.ShowError($"Ошибка: {ex.Message}");
                    }
                }
            }
        }

        private async Task ExportAsync()
        {
            var dialog = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = $"Материалы_{DateTime.Now:yyyyMMdd}.csv" };
            if (dialog.ShowDialog() == true)
            {
                var columns = new Dictionary<string, Func<Material, object?>>
                {
                    { "ID", x => x.Id },
                    { "Наименование", x => x.Name },
                    { "Остаток", x => x.Quantity },
                    { "Описание", x => x.Description }
                };
                await _exportService.ExportToCsvAsync(Materials, dialog.FileName, columns);
                _notificationService.Show("Экспорт выполнен");
            }
        }
    }
}