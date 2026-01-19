using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MatCount.Services.Interfaces
{
    public interface IExportService
    {
        Task ExportToCsvAsync<T>(IEnumerable<T> data, string filePath, Dictionary<string, Func<T, object?>> columns);
    }
}