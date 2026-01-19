using System;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using Microsoft.Data.SqlClient;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;
using System.Collections.Generic;
using System.Linq;

namespace MatCount.ViewModels
{
    public class SuppliersViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly IExportService _exportService;
        private readonly INotificationService _notificationService;

        private ObservableCollection<Supplier> _suppliers;
        private Supplier? _selectedSupplier;
        private string _searchText = string.Empty;

        // Режим редактирования на панели
        private bool _isEditMode;
        private int? _editingId;

        // Поля формы
        private string _name = string.Empty;
        private string _address = string.Empty;
        private string _phoneNumber = string.Empty;
        private string? _fax;
        private string? _note;


        private static readonly Regex NameRegex = new Regex(@"^[А-ЯЁ][а-яёА-ЯЁ0-9\s\-\""«»]*$", RegexOptions.Compiled);

        // 2. Телефон: Строгая маска +7(XXX)XXXXXXX
        private static readonly Regex PhoneRegex = new Regex(@"^\+7\(\d{3}\)\d{7}$", RegexOptions.Compiled);

        // 3. Адрес: Должен содержать "ул." и "д."
        // Пример: ул.Ленина д.5
        private static readonly Regex AddressRegex = new Regex(@"^ул\.\s?.*\s?д\.\s?.*", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        // 4. Факс: Только цифры, не более 10
        private static readonly Regex FaxRegex = new Regex(@"^\d{0,10}$", RegexOptions.Compiled);

        public SuppliersViewModel(IDataService dataService, IExportService exportService, INotificationService notificationService)
        {
            _dataService = dataService;
            _exportService = exportService;
            _notificationService = notificationService;
            _suppliers = new ObservableCollection<Supplier>();

            LoadDataCommand = new RelayCommand(async _ => await LoadDataAsync());
            SaveCommand = new RelayCommand(async _ => await SaveAsync(), _ => CanSave());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedSupplier != null);
            EditCommand = new RelayCommand(StartEdit, _ => SelectedSupplier != null);
            CancelEditCommand = new RelayCommand(_ => ResetForm());
            ExportCommand = new RelayCommand(async _ => await ExportAsync());

            _ = LoadDataAsync();
        }

        public string PanelTitle => IsEditMode ? "Редактирование" : "Новый поставщик";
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

        public ObservableCollection<Supplier> Suppliers { get => _suppliers; set => Set(ref _suppliers, value); }
        public Supplier? SelectedSupplier { get => _selectedSupplier; set => Set(ref _selectedSupplier, value); }
        public string SearchText { get => _searchText; set => Set(ref _searchText, value); }

        public string Name { get => _name; set => Set(ref _name, value); }

        public string Address { get => _address; set => Set(ref _address, value); }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                string digits = new string(value.Where(char.IsDigit).ToArray());

                if (digits.Length == 10 && !value.StartsWith("+7"))
                {
                    string formatted = $"+7({digits.Substring(0, 3)}){digits.Substring(3)}";
                    Set(ref _phoneNumber, formatted);
                }
                else if (digits.Length == 11 && (digits.StartsWith("7") || digits.StartsWith("8")) && !value.StartsWith("+7"))
                {
                    string clean = digits.Substring(1);
                    string formatted = $"+7({clean.Substring(0, 3)}){clean.Substring(3)}";
                    Set(ref _phoneNumber, formatted);
                }
                else
                {
                    Set(ref _phoneNumber, value);
                }
            }
        }

        public string? Fax
        {
            get => _fax;
            set
            {
                if (string.IsNullOrEmpty(value) || FaxRegex.IsMatch(value))
                {
                    Set(ref _fax, value);
                }
            }
        }

        public string? Note { get => _note; set => Set(ref _note, value); }

        public ICommand LoadDataCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand ExportCommand { get; }

        public async Task LoadDataAsync()
        {
            var data = await _dataService.GetSuppliersAsync();
            Suppliers = new ObservableCollection<Supplier>(data);
        }

        private async Task ExportAsync()
        {
            var dialog = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = $"Поставщики_{DateTime.Now:yyyyMMdd}.csv" };
            if (dialog.ShowDialog() == true)
            {
                var columns = new Dictionary<string, Func<Supplier, object?>>
                {
                    { "ID", x => x.Id },
                    { "Название", x => x.Name },
                    { "Телефон", x => x.PhoneNumber },
                    { "Адрес", x => x.Address }
                };
                await _exportService.ExportToCsvAsync(Suppliers, dialog.FileName, columns);
                _notificationService.Show("Экспорт выполнен успешно");
            }
        }

        private bool CanSave() => !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Address) && !string.IsNullOrWhiteSpace(PhoneNumber);

        private bool ValidateInput()
        {
            if (!NameRegex.IsMatch(Name))
            {
                _notificationService.ShowWarning("Название должно быть на кириллице и начинаться с заглавной буквы.");
                return false;
            }

            if (!PhoneRegex.IsMatch(PhoneNumber))
            {
                _notificationService.ShowWarning("Телефон должен соответствовать формату: +7(XXX)XXXXXXX");
                return false;
            }

            if (!AddressRegex.IsMatch(Address))
            {
                _notificationService.ShowWarning("Адрес должен содержать 'ул.' и 'д.' (например: ул.Ленина д.1)");
                return false;
            }

            if (!string.IsNullOrEmpty(Fax) && Fax.Length > 10)
            {
                _notificationService.ShowWarning("Факс не может содержать более 10 цифр");
                return false;
            }

            return true;
        }

        private void StartEdit(object? parameter)
        {
            if (SelectedSupplier == null) return;
            Name = SelectedSupplier.Name;
            Address = SelectedSupplier.Address;
            PhoneNumber = SelectedSupplier.PhoneNumber;
            Fax = SelectedSupplier.Fax;
            Note = SelectedSupplier.Note;
            _editingId = SelectedSupplier.Id;
            IsEditMode = true;
        }

        private void ResetForm()
        {
            Name = Address = PhoneNumber = string.Empty;
            Fax = Note = null;
            _editingId = null;
            IsEditMode = false;
            SelectedSupplier = null;
        }

        private async Task SaveAsync()
        {
            if (!ValidateInput()) return;
            try
            {
                var supplier = new Supplier { Name = Name, Address = Address, PhoneNumber = PhoneNumber, Fax = Fax, Note = Note };

                if (IsEditMode && _editingId.HasValue)
                {
                    supplier.Id = _editingId.Value;
                    await _dataService.UpdateSupplierAsync(supplier);
                    _notificationService.Show("Данные поставщика обновлены");
                }
                else
                {
                    await _dataService.AddSupplierAsync(supplier);
                    _notificationService.Show("Новый поставщик добавлен");
                }

                await LoadDataAsync();
                ResetForm();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) _notificationService.ShowError("Поставщик с такими данными уже существует");
                else _notificationService.ShowError($"Ошибка БД: {ex.Message}");
            }
            catch (Exception ex) { _notificationService.ShowError($"Ошибка: {ex.Message}"); }
        }

        private async Task DeleteAsync()
        {
            if (SelectedSupplier != null && System.Windows.MessageBox.Show("Удалить поставщика?", "Подтверждение", System.Windows.MessageBoxButton.YesNo) == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    await _dataService.DeleteSupplierAsync(SelectedSupplier.Id);
                    if (IsEditMode && _editingId == SelectedSupplier.Id) ResetForm();
                    await LoadDataAsync();
                    _notificationService.Show("Поставщик удален");
                }
                catch (SqlException ex) when (ex.Number == 547) { _notificationService.ShowWarning("Невозможно удалить: поставщик используется"); }
                catch (Exception ex) { _notificationService.ShowError($"Ошибка удаления: {ex.Message}"); }
            }
        }
    }
}