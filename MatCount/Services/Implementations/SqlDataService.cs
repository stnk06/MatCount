using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class SqlDataService : IDataService
    {
        private readonly IMaterialService _materialService;
        private readonly ISupplierService _supplierService;
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly IDictionaryService _dictionaryService;
        private readonly IPurchaseService _purchaseService;
        private readonly IMaterialUsageService _materialUsageService;
        private readonly IReportService _reportService;

        public SqlDataService(DbConnectionFactory connectionFactory)
        {
            _materialService = new MaterialService(connectionFactory);
            _supplierService = new SupplierService(connectionFactory);
            _productService = new ProductService(connectionFactory);
            _orderService = new OrderService(connectionFactory);
            _dictionaryService = new DictionaryService(connectionFactory);
            _purchaseService = new PurchaseService(connectionFactory);
            _materialUsageService = new MaterialUsageService(connectionFactory);
            _reportService = new ReportService(connectionFactory);
        }

        public Task<IEnumerable<Material>> GetMaterialsAsync() => _materialService.GetMaterialsAsync();
        public Task AddMaterialAsync(Material material) => _materialService.AddMaterialAsync(material);
        public Task UpdateMaterialAsync(Material material) => _materialService.UpdateMaterialAsync(material);
        public Task DeleteMaterialAsync(int id) => _materialService.DeleteMaterialAsync(id);

        public Task<IEnumerable<Supplier>> GetSuppliersAsync() => _supplierService.GetSuppliersAsync();
        public Task AddSupplierAsync(Supplier supplier) => _supplierService.AddSupplierAsync(supplier);
        public Task UpdateSupplierAsync(Supplier supplier) => _supplierService.UpdateSupplierAsync(supplier);
        public Task DeleteSupplierAsync(int id) => _supplierService.DeleteSupplierAsync(id);

        public Task<IEnumerable<Product>> GetProductsAsync() => _productService.GetProductsAsync();
        public Task AddProductAsync(Product product) => _productService.AddProductAsync(product);
        public Task UpdateProductAsync(Product product) => _productService.UpdateProductAsync(product);
        public Task DeleteProductAsync(int id) => _productService.DeleteProductAsync(id);
        public Task<IEnumerable<Ingredient>> GetIngredientsByProductAsync(int productId) => _productService.GetIngredientsByProductAsync(productId);
        public Task AddIngredientAsync(Ingredient ingredient) => _productService.AddIngredientAsync(ingredient);
        public Task DeleteIngredientAsync(int id) => _productService.DeleteIngredientAsync(id);

        public Task<IEnumerable<Order>> GetOrdersAsync() => _orderService.GetOrdersAsync();
        public Task AddOrderAsync(Order order) => _orderService.AddOrderAsync(order);
        public Task UpdateOrderAsync(Order order) => _orderService.UpdateOrderAsync(order);
        public Task CompleteOrderAsync(int code) => _orderService.CompleteOrderAsync(code);
        public Task CancelOrderAsync(int code) => _orderService.CancelOrderAsync(code); 
        public Task<IEnumerable<Position>> GetPositionsByOrderAsync(int orderCode) => _orderService.GetPositionsByOrderAsync(orderCode);
        public Task AddPositionAsync(Position position) => _orderService.AddPositionAsync(position);
        public Task DeletePositionAsync(int id) => _orderService.DeletePositionAsync(id);

        public Task<IEnumerable<Category>> GetCategoriesAsync() => _dictionaryService.GetCategoriesAsync();
        public Task AddCategoryAsync(Category category) => _dictionaryService.AddCategoryAsync(category);
        public Task DeleteCategoryAsync(int id) => _dictionaryService.DeleteCategoryAsync(id);

        public Task<IEnumerable<Unit>> GetUnitsAsync() => _dictionaryService.GetUnitsAsync();
        public Task AddUnitAsync(Unit unit) => _dictionaryService.AddUnitAsync(unit);
        public Task DeleteUnitAsync(int id) => _dictionaryService.DeleteUnitAsync(id);

        public Task<IEnumerable<Color>> GetColorsAsync() => _dictionaryService.GetColorsAsync();
        public Task AddColorAsync(Color color) => _dictionaryService.AddColorAsync(color);
        public Task DeleteColorAsync(int id) => _dictionaryService.DeleteColorAsync(id);

        public Task<IEnumerable<MarketPlace>> GetMarketPlacesAsync() => _dictionaryService.GetMarketPlacesAsync();
        public Task AddMarketPlaceAsync(MarketPlace marketPlace) => _dictionaryService.AddMarketPlaceAsync(marketPlace);
        public Task DeleteMarketPlaceAsync(int id) => _dictionaryService.DeleteMarketPlaceAsync(id);

        public Task<IEnumerable<PurchaseOffer>> GetPurchaseOffersAsync() => _purchaseService.GetPurchaseOffersAsync();
        public Task AddPurchaseOfferAsync(PurchaseOffer offer) => _purchaseService.AddPurchaseOfferAsync(offer);
        public Task DeletePurchaseOfferAsync(int id) => _purchaseService.DeletePurchaseOfferAsync(id);
        public Task<IEnumerable<Purchase>> GetPurchasesAsync() => _purchaseService.GetPurchasesAsync();
        public Task AddPurchaseAsync(Purchase purchase) => _purchaseService.AddPurchaseAsync(purchase);

        public Task<IEnumerable<MaterialUsing>> GetMaterialUsagesAsync() => _materialUsageService.GetMaterialUsagesAsync();
        public Task AddMaterialUsageAsync(MaterialUsing usage) => _materialUsageService.AddMaterialUsageAsync(usage);
        public Task DeleteMaterialUsageAsync(int id) => _materialUsageService.DeleteMaterialUsageAsync(id);

        public Task<IEnumerable<FinancialStats>> GetFinancialStatsAsync(DateTime startDate, DateTime endDate) => _reportService.GetFinancialStatsAsync(startDate, endDate);
        public Task<IEnumerable<MaterialStats>> GetTopMaterialsUsageAsync(DateTime startDate, DateTime endDate) => _reportService.GetTopMaterialsUsageAsync(startDate, endDate);
        public Task<IEnumerable<SupplierPurchaseReportItem>> GetSupplierReportAsync(DateTime startDate, DateTime endDate) => _reportService.GetSupplierReportAsync(startDate, endDate);
        public Task<IEnumerable<CategoryProductReportItem>> GetProductCatalogReportAsync() => _reportService.GetProductCatalogReportAsync();
        public Task<IEnumerable<MaterialUsageReportItem>> GetDetailedUsageReportAsync(DateTime startDate, DateTime endDate) => _reportService.GetDetailedUsageReportAsync(startDate, endDate);
    }
}