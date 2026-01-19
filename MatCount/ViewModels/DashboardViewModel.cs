using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;

namespace MatCount.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;

        private int _materialsCount;
        private int _productsCount;
        private int _activeOrdersCount;
        private int _lowStockCount;

        private ObservableCollection<Order> _recentOrders;
        private ObservableCollection<Material> _lowStockMaterials;

        public DashboardViewModel(IDataService dataService)
        {
            _dataService = dataService;
            _recentOrders = new ObservableCollection<Order>();
            _lowStockMaterials = new ObservableCollection<Material>();

            _ = LoadDashboardDataAsync();
        }

        public int MaterialsCount { get => _materialsCount; set => Set(ref _materialsCount, value); }
        public int ProductsCount { get => _productsCount; set => Set(ref _productsCount, value); }
        public int ActiveOrdersCount { get => _activeOrdersCount; set => Set(ref _activeOrdersCount, value); }
        public int LowStockCount { get => _lowStockCount; set => Set(ref _lowStockCount, value); }

        public ObservableCollection<Order> RecentOrders
        {
            get => _recentOrders;
            set => Set(ref _recentOrders, value);
        }

        public ObservableCollection<Material> LowStockMaterials
        {
            get => _lowStockMaterials;
            set => Set(ref _lowStockMaterials, value);
        }

        private async Task LoadDashboardDataAsync()
        {
            var materials = (await _dataService.GetMaterialsAsync()).ToList();
            var products = (await _dataService.GetProductsAsync()).ToList();
            var orders = (await _dataService.GetOrdersAsync()).ToList();
            var suppliers = (await _dataService.GetSuppliersAsync()).ToList();

            MaterialsCount = materials.Count;
            ProductsCount = products.Count;

            ActiveOrdersCount = orders.Count(o => !o.Execution);

            var lowStock = materials.Where(m => m.Quantity < 10).ToList();
            LowStockCount = lowStock.Count;
            LowStockMaterials = new ObservableCollection<Material>(lowStock.Take(5));

            var recent = orders.OrderByDescending(o => o.Date).Take(5);
            RecentOrders = new ObservableCollection<Order>(recent);
        }
    }
}