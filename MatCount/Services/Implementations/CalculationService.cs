using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class CalculationService : ICalculationService
    {
        private readonly IDataService _dataService;

        public CalculationService(IDataService dataService)
        {
            _dataService = dataService;
        }

        public async Task<IEnumerable<DeficitItem>> CalculateDeficitAsync()
        {
            var orders = await _dataService.GetOrdersAsync();

            var activeOrders = orders.Where(o => !o.Execution && !o.IsCancelled).ToList();

            if (!activeOrders.Any())
                return Enumerable.Empty<DeficitItem>();

            var requirements = new Dictionary<int, int>();

            foreach (var order in activeOrders)
            {
                var positions = await _dataService.GetPositionsByOrderAsync(order.Code);

                foreach (var position in positions)
                {
                    var ingredients = await _dataService.GetIngredientsByProductAsync(position.ProductId);

                    foreach (var ingredient in ingredients)
                    {
                        if (requirements.ContainsKey(ingredient.MaterialId))
                        {
                            requirements[ingredient.MaterialId] += ingredient.Quantity;
                        }
                        else
                        {
                            requirements.Add(ingredient.MaterialId, ingredient.Quantity);
                        }
                    }
                }
            }

            var deficitList = new List<DeficitItem>();
            var allMaterials = await _dataService.GetMaterialsAsync();
            var units = await _dataService.GetUnitsAsync();
            var allOffers = await _dataService.GetPurchaseOffersAsync();

            foreach (var req in requirements)
            {
                var materialId = req.Key;
                var requiredQty = req.Value;

                var material = allMaterials.FirstOrDefault(m => m.Id == materialId);
                if (material == null) continue;

                var stockQty = material.Quantity;

                var deficitQty = Math.Max(0, requiredQty - stockQty);

                var unit = units.FirstOrDefault(u => u.Id == material.UnitId)?.Name ?? string.Empty;

                decimal estimatedCost = 0;

                if (deficitQty > 0)
                {
                    var bestOffer = allOffers
                        .Where(o => o.MaterialId == materialId && o.UnitId == material.UnitId)
                        .OrderBy(o => o.Cost)
                        .FirstOrDefault();

                    if (bestOffer != null)
                    {
                        estimatedCost = deficitQty * bestOffer.Cost;
                    }
                }


                deficitList.Add(new DeficitItem
                {
                    MaterialName = material.Name,
                    UnitName = unit,
                    RequiredQuantity = requiredQty,
                    StockQuantity = stockQty,
                    DeficitQuantity = deficitQty,
                    EstimatedCost = estimatedCost
                });
            }

            return deficitList.OrderByDescending(x => x.DeficitQuantity > 0).ThenBy(x => x.MaterialName);
        }
    }
}