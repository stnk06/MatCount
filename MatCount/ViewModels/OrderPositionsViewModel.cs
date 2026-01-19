using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;

namespace MatCount.ViewModels
{
    public class OrderPositionsViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly Order _order;
        private ObservableCollection<Position> _positions;
        private ObservableCollection<Product> _availableProducts;
        private Product? _selectedProductToAdd;
        private Position? _selectedPosition;

        public OrderPositionsViewModel(IDataService dataService, Order order)
        {
            _dataService = dataService;
            _order = order;
            _positions = new ObservableCollection<Position>();
            _availableProducts = new ObservableCollection<Product>();

            AddCommand = new RelayCommand(async _ => await AddAsync(), _ => SelectedProductToAdd != null);
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedPosition != null);

            LoadData();
        }

        public string OrderTitle => $"Заказ №{_order.Code} от {_order.Date:dd.MM.yyyy}";

        public ObservableCollection<Position> Positions
        {
            get => _positions;
            set => Set(ref _positions, value);
        }

        public ObservableCollection<Product> AvailableProducts
        {
            get => _availableProducts;
            set => Set(ref _availableProducts, value);
        }

        public Product? SelectedProductToAdd
        {
            get => _selectedProductToAdd;
            set => Set(ref _selectedProductToAdd, value);
        }

        public Position? SelectedPosition
        {
            get => _selectedPosition;
            set => Set(ref _selectedPosition, value);
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        private async void LoadData()
        {
            var products = await _dataService.GetProductsAsync();
            AvailableProducts = new ObservableCollection<Product>(products);

            await LoadPositions();
        }

        private async Task LoadPositions()
        {
            var list = await _dataService.GetPositionsByOrderAsync(_order.Code);
            Positions = new ObservableCollection<Position>(list);
        }

        private async Task AddAsync()
        {
            if (SelectedProductToAdd == null) return;

            var position = new Position
            {
                OrderCode = _order.Code,
                ProductId = SelectedProductToAdd.Id
            };

            await _dataService.AddPositionAsync(position);
            await LoadPositions();

            SelectedProductToAdd = null;
        }

        private async Task DeleteAsync()
        {
            if (SelectedPosition != null)
            {
                await _dataService.DeletePositionAsync(SelectedPosition.Id);
                await LoadPositions();
            }
        }
    }
}