using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;

namespace MatCount.ViewModels
{
    public class AddProductViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly Product? _editingProduct;

        private ObservableCollection<Category> _categories;
        private ObservableCollection<Color> _colors;

        // Новые свойства для Артикула
        private ObservableCollection<string> _prefixes;
        private string _selectedPrefix = string.Empty;
        private string _articleNumber = string.Empty;

        private string _name = string.Empty;
        private string? _description;
        private Category? _selectedCategory;
        private Color? _selectedColor;

        public AddProductViewModel(IDataService dataService, Product? productToEdit = null)
        {
            _dataService = dataService;
            _editingProduct = productToEdit;

            _categories = new ObservableCollection<Category>();
            _colors = new ObservableCollection<Color>();
            _prefixes = new ObservableCollection<string>();

            SaveCommand = new RelayCommand(async p => await SaveAsync(p), _ => CanSave());

            _ = InitializeAsync();
        }

        public string WindowTitle => _editingProduct == null ? "Новое изделие" : "Редактирование изделия";
        public string SaveButtonText => _editingProduct == null ? "Создать" : "Сохранить";

        public ObservableCollection<string> Prefixes
        {
            get => _prefixes;
            set => Set(ref _prefixes, value);
        }

        public string SelectedPrefix
        {
            get => _selectedPrefix;
            set => Set(ref _selectedPrefix, value);
        }

        public string ArticleNumber
        {
            get => _articleNumber;
            set => Set(ref _articleNumber, value);
        }

        public string Name { get => _name; set => Set(ref _name, value); }
        public string? Description { get => _description; set => Set(ref _description, value); }

        public ObservableCollection<Category> Categories { get => _categories; set => Set(ref _categories, value); }
        public ObservableCollection<Color> Colors { get => _colors; set => Set(ref _colors, value); }

        public Category? SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (Set(ref _selectedCategory, value))
                {
                    UpdatePrefixBasedOnCategory();
                }
            }
        }

        public Color? SelectedColor { get => _selectedColor; set => Set(ref _selectedColor, value); }

        public ICommand SaveCommand { get; }

        private async Task InitializeAsync()
        {
            var cats = await _dataService.GetCategoriesAsync();
            Categories = new ObservableCollection<Category>(cats);

            var cols = await _dataService.GetColorsAsync();
            Colors = new ObservableCollection<Color>(cols);

            if (_editingProduct != null)
            {
                Name = _editingProduct.Name;
                Description = _editingProduct.Description;

                SelectedCategory = Categories.FirstOrDefault(c => c.Id == _editingProduct.CategoryId);
                SelectedColor = Colors.FirstOrDefault(c => c.Id == _editingProduct.ColorId);

                var parts = _editingProduct.Article.Split('-');
                if (parts.Length == 2)
                {
                    if (!Prefixes.Contains(parts[0]))
                    {
                        Prefixes.Add(parts[0]);
                    }
                    SelectedPrefix = parts[0];
                    ArticleNumber = parts[1];
                }
                else
                {
                    // Если формат нестандартный
                    if (!Prefixes.Contains("OTHER")) Prefixes.Add("OTHER");
                    SelectedPrefix = "OTHER";
                    ArticleNumber = _editingProduct.Article;
                }
            }
        }

        private void UpdatePrefixBasedOnCategory()
        {
            // Если мы находимся в режиме загрузки данных (редактирование) и префикс уже установлен, 
            // можно добавить логику проверки, но обычно при смене категории пользователем префикс должен меняться.

            if (_selectedCategory != null && !string.IsNullOrWhiteSpace(_selectedCategory.Name))
            {
                // Берем первые 3 буквы названия категории в верхнем регистре
                string newPrefix = _selectedCategory.Name.Length >= 3
                    ? _selectedCategory.Name.Substring(0, 3).ToUpper()
                    : _selectedCategory.Name.ToUpper();

                if (!Prefixes.Contains(newPrefix))
                {
                    Prefixes.Add(newPrefix);
                }
                SelectedPrefix = newPrefix;
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(SelectedPrefix) &&
                   !string.IsNullOrWhiteSpace(ArticleNumber) &&
                   !string.IsNullOrWhiteSpace(Name) &&
                   SelectedCategory != null &&
                   SelectedColor != null;
        }

        private async Task SaveAsync(object? parameter)
        {
            try
            {
                // Склеиваем Артикул
                var fullArticle = $"{SelectedPrefix}-{ArticleNumber}";

                var product = new Product
                {
                    Article = fullArticle,
                    Name = Name,
                    Description = Description,
                    CategoryId = SelectedCategory!.Id,
                    ColorId = SelectedColor!.Id
                };

                if (_editingProduct != null)
                {
                    product.Id = _editingProduct.Id;
                    await _dataService.UpdateProductAsync(product);
                    MessageBox.Show("Изделие успешно обновлено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _dataService.AddProductAsync(product);
                    MessageBox.Show("Новое изделие создано.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                if (parameter is Window window)
                {
                    window.DialogResult = true;
                    window.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}