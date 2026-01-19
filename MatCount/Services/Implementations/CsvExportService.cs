using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class CsvExportService : IExportService
    {
        public async Task ExportToCsvAsync<T>(IEnumerable<T> data, string filePath, Dictionary<string, Func<T, object?>> columns)
        {
            var content = new StringBuilder();

            content.AppendLine(string.Join(";", columns.Keys));

            foreach (var item in data)
            {
                var rowValues = new List<string>();
                foreach (var column in columns)
                {
                    var value = column.Value(item);
                    var stringValue = value?.ToString() ?? "";

                    if (stringValue.Contains(";") || stringValue.Contains("\"") || stringValue.Contains("\n"))
                    {
                        stringValue = $"\"{stringValue.Replace("\"", "\"\"")}\"";
                    }

                    rowValues.Add(stringValue);
                }
                content.AppendLine(string.Join(";", rowValues));
            }

            await File.WriteAllTextAsync(filePath, content.ToString(), Encoding.UTF8);
        }
    }
}