using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;

namespace MatCount.ViewModels
{
    public class ProductIngredientsViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly Product _product;
        private ObservableCollection<Ingredient> _ingredients;
        private ObservableCollection<Material> _availableMaterials;
        private Material? _selectedMaterialToAdd;
        private int _quantityToAdd;
        private Ingredient? _selectedIngredient;

        public ProductIngredientsViewModel(IDataService dataService, Product product)
        {
            _dataService = dataService;
            _product = product;
            _ingredients = new ObservableCollection<Ingredient>();
            _availableMaterials = new ObservableCollection<Material>();

            AddCommand = new RelayCommand(async _ => await AddAsync(), _ => SelectedMaterialToAdd != null && QuantityToAdd > 0);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedIngredient != null);

            LoadData();
        }

        public string ProductTitle => $"{_product.Name} ({_product.Article})";

        public ObservableCollection<Ingredient> Ingredients
        {
            get => _ingredients;
            set => Set(ref _ingredients, value);
        }

        public ObservableCollection<Material> AvailableMaterials
        {
            get => _availableMaterials;
            set => Set(ref _availableMaterials, value);
        }

        public Material? SelectedMaterialToAdd
        {
            get => _selectedMaterialToAdd;
            set => Set(ref _selectedMaterialToAdd, value);
        }

        public int QuantityToAdd
        {
            get => _quantityToAdd;
            set => Set(ref _quantityToAdd, value);
        }

        public Ingredient? SelectedIngredient
        {
            get => _selectedIngredient;
            set => Set(ref _selectedIngredient, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        private async void LoadData()
        {
            var materials = await _dataService.GetMaterialsAsync();
            AvailableMaterials = new ObservableCollection<Material>(materials);

            await LoadIngredients();
        }

        private async Task LoadIngredients()
        {
            var list = await _dataService.GetIngredientsByProductAsync(_product.Id);
            Ingredients = new ObservableCollection<Ingredient>(list);
        }

        private async Task AddAsync()
        {
            if (SelectedMaterialToAdd == null) return;

            var ingredient = new Ingredient
            {
                ProductId = _product.Id,
                MaterialId = SelectedMaterialToAdd.Id,
                Quantity = QuantityToAdd
            };

            await _dataService.AddIngredientAsync(ingredient);
            await LoadIngredients();

            QuantityToAdd = 0;
            SelectedMaterialToAdd = null;
        }

        private async Task DeleteAsync()
        {
            if (SelectedIngredient != null)
            {
                await _dataService.DeleteIngredientAsync(SelectedIngredient.Id);
                await LoadIngredients();
            }
        }
    }
}