using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Interfaces
{
    public interface IDataService :
        IMaterialService,
        ISupplierService,
        IProductService,
        IOrderService,
        IDictionaryService,
        IPurchaseService,
        IMaterialUsageService,
        IReportService
    {
    }
}