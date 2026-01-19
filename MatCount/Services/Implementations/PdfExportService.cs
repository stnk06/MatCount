using System;
using System.Collections.Generic;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MatCount.Models;
using MatCount.Services.Interfaces;

namespace MatCount.Services.Implementations
{
    public class PdfExportService : IPdfExportService
    {
        // 1. Отчет по поставщикам (Группировка по SupplierName)
        public void GenerateSupplierReport(IEnumerable<SupplierPurchaseReportItem> data, string filePath, DateTime start, DateTime end)
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    SetupPage(page, "ОТЧЕТ ПО ЗАКУПКАМ И ПОСТАВЩИКАМ", start, end);

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        var groupedData = data.GroupBy(x => x.SupplierName);
                        decimal totalGrand = 0;

                        foreach (var group in groupedData)
                        {
                            var groupSum = group.Sum(x => x.Cost);
                            totalGrand += groupSum;

                            col.Item().PaddingTop(10).Text(text =>
                            {
                                text.Span("Поставщик: ").SemiBold().FontSize(12);
                                text.Span(group.Key).FontSize(12).Bold().FontColor(Colors.Blue.Medium);
                            });

                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(2); // Дата
                                    columns.RelativeColumn(4); // Материал
                                    columns.RelativeColumn(2); // Кол-во
                                    columns.RelativeColumn(2); // Стоимость
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("Дата");
                                    header.Cell().Element(CellStyle).Text("Материал");
                                    header.Cell().Element(CellStyle).Text("Количество");
                                    header.Cell().Element(CellStyle).Text("Сумма (₽)");
                                });

                                foreach (var item in group)
                                {
                                    table.Cell().Element(CellStyle).Text($"{item.Date:dd.MM.yyyy}");
                                    table.Cell().Element(CellStyle).Text(item.MaterialName);
                                    table.Cell().Element(CellStyle).Text(item.Quantity.ToString());
                                    table.Cell().Element(CellStyle).Text($"{item.Cost:N2}");
                                }

                                // Итог по группе
                                table.Footer(footer =>
                                {
                                    footer.Cell().ColumnSpan(3).Element(FooterStyle).Text("Итого по поставщику:");
                                    footer.Cell().Element(FooterStyle).Text($"{groupSum:N2}");
                                });
                            });
                        }

                        // Общий итог
                        col.Item().PaddingTop(20).LineHorizontal(1).LineColor(Colors.Grey.Medium);
                        col.Item().PaddingTop(5).Row(row =>
                        {
                            row.RelativeItem().Text("ОБЩАЯ СУММА ЗАКУПОК:").FontSize(14).Bold();
                            row.RelativeItem().AlignRight().Text($"{totalGrand:N2} ₽").FontSize(14).Bold().FontColor(Colors.Green.Darken2);
                        });
                    });

                    SetupFooter(page);
                });
            }).GeneratePdf(filePath);
        }

        // 2. Каталог продукции (Группировка по CategoryName)
        public void GenerateProductCatalog(IEnumerable<CategoryProductReportItem> data, string filePath)
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    SetupPage(page, "КАТАЛОГ ВЫПУСКАЕМОЙ ПРОДУКЦИИ", null, null);

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        var groupedData = data.GroupBy(x => x.CategoryName);

                        foreach (var group in groupedData)
                        {
                            col.Item().PaddingTop(15).Background(Colors.Grey.Lighten3).Padding(5).Text(text =>
                            {
                                text.Span(group.Key).FontSize(14).Bold().FontColor(Colors.DeepOrange.Darken2);
                                text.Span($" (Позиций: {group.Count()})").FontSize(10);
                            });

                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(100); // Артикул
                                    columns.RelativeColumn();    // Название
                                    columns.ConstantColumn(100); // Цвет
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("Артикул");
                                    header.Cell().Element(CellStyle).Text("Наименование изделия");
                                    header.Cell().Element(CellStyle).Text("Цвет");
                                });

                                foreach (var item in group)
                                {
                                    table.Cell().Element(CellStyle).Text(item.Article);
                                    table.Cell().Element(CellStyle).Text(item.ProductName);
                                    table.Cell().Element(CellStyle).Text(item.ColorName);
                                }
                            });
                        }
                    });

                    SetupFooter(page);
                });
            }).GeneratePdf(filePath);
        }

        // 3. Детальный расход (Группировка по MaterialName)
        public void GenerateUsageReport(IEnumerable<MaterialUsageReportItem> data, string filePath, DateTime start, DateTime end)
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    SetupPage(page, "ОТЧЕТ О РАСХОДЕ МАТЕРИАЛОВ", start, end);

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        var groupedData = data.GroupBy(x => x.MaterialName);

                        foreach (var group in groupedData)
                        {
                            var totalQty = group.Sum(x => x.Quantity);
                            var unit = group.First().UnitName;

                            col.Item().PaddingTop(10).Row(row =>
                            {
                                row.RelativeItem().Text(group.Key).FontSize(12).Bold().FontColor(Colors.Teal.Darken2);
                                row.RelativeItem().AlignRight().Text($"Всего: {totalQty} {unit}").FontSize(12).Bold();
                            });

                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.RelativeColumn(); // Дата
                                    columns.RelativeColumn(); // Количество
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Text("Дата операции");
                                    header.Cell().Element(CellStyle).Text($"Количество ({unit})");
                                });

                                foreach (var item in group)
                                {
                                    table.Cell().Element(CellStyle).Text($"{item.Date:dd.MM.yyyy}");
                                    table.Cell().Element(CellStyle).Text(item.Quantity.ToString());
                                }
                            });
                        }
                    });

                    SetupFooter(page);
                });
            }).GeneratePdf(filePath);
        }

        // --- Вспомогательные методы стилизации ---

        private void SetupPage(PageDescriptor page, string title, DateTime? start, DateTime? end)
        {
            // Исправлено: Явное указание QuestPDF.Infrastructure.Unit для устранения конфликта с MatCount.Models.Unit
            page.Margin(2, QuestPDF.Infrastructure.Unit.Centimetre);
            page.PageColor(Colors.White);
            page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));

            page.Header().Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    // Обновленное название приложения в отчетах
                    col.Item().Text("СУМ — система учёта материалов").FontSize(20).SemiBold().FontColor(Colors.Blue.Darken2);
                    col.Item().Text(title).FontSize(16).Bold();
                    if (start.HasValue && end.HasValue)
                    {
                        col.Item().Text($"Период: с {start.Value:dd.MM.yyyy} по {end.Value:dd.MM.yyyy}").FontSize(10).Italic();
                    }
                    col.Item().Text($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}");
                });
            });
        }

        private void SetupFooter(PageDescriptor page)
        {
            page.Footer().AlignCenter().Text(x =>
            {
                x.Span("Страница ");
                x.CurrentPageNumber();
                x.Span(" из ");
                x.TotalPages();
            });
        }

        static IContainer CellStyle(IContainer container)
        {
            return container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
        }

        static IContainer FooterStyle(IContainer container)
        {
            return container.BorderTop(1).BorderColor(Colors.Black).PaddingVertical(5).AlignRight().PaddingRight(5);
        }
    }
}