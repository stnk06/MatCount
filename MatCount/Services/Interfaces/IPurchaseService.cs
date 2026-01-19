using System.Collections.Generic;
using System.Threading.Tasks;
using MatCount.Models;

namespace MatCount.Services.Interfaces
{
    public interface IPurchaseService
    {
        Task<IEnumerable<PurchaseOffer>> GetPurchaseOffersAsync();
        Task AddPurchaseOfferAsync(PurchaseOffer offer);
        Task DeletePurchaseOfferAsync(int id);
        Task<IEnumerable<Purchase>> GetPurchasesAsync();
        Task AddPurchaseAsync(Purchase purchase);
    }
}