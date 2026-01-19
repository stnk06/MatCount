using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Win32;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace MatCount.ViewModels
{
    public class ReportsViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly IPdfExportService _pdfService;
        private readonly INotificationService _notificationService;

        private DateTime _startDate = DateTime.Today.AddMonths(-1);
        private DateTime _endDate = DateTime.Today;

        private ISeries[] _financialSeries;
        private Axis[] _financialXAxes;
        private ISeries[] _topMaterialsSeries;
        private Axis[] _topMaterialsXAxes;

        public ReportsViewModel(IDataService dataService, IPdfExportService pdfService, INotificationService notificationService)
        {
            _dataService = dataService;
            _pdfService = pdfService;
            _notificationService = notificationService;

            _financialSeries = Array.Empty<ISeries>();
            _financialXAxes = new Axis[] { new Axis { Name = "Дата" } };
            _topMaterialsSeries = Array.Empty<ISeries>();
            _topMaterialsXAxes = new Axis[] { new Axis { Name = "Материалы" } };

            GenerateCommand = new RelayCommand(async _ => await GenerateReportAsync());

            ExportSupplierReportCommand = new RelayCommand(async _ => await ExportSupplierReportAsync());
            ExportProductReportCommand = new RelayCommand(async _ => await ExportProductReportAsync());
            ExportUsageReportCommand = new RelayCommand(async _ => await ExportUsageReportAsync());
        }

        public DateTime StartDate { get => _startDate; set => Set(ref _startDate, value); }
        public DateTime EndDate { get => _endDate; set => Set(ref _endDate, value); }

        public ISeries[] FinancialSeries { get => _financialSeries; set => Set(ref _financialSeries, value); }
        public Axis[] FinancialXAxes { get => _financialXAxes; set => Set(ref _financialXAxes, value); }
        public ISeries[] TopMaterialsSeries { get => _topMaterialsSeries; set => Set(ref _topMaterialsSeries, value); }
        public Axis[] TopMaterialsXAxes { get => _topMaterialsXAxes; set => Set(ref _topMaterialsXAxes, value); }

        public ICommand GenerateCommand { get; }
        public ICommand ExportSupplierReportCommand { get; }
        public ICommand ExportProductReportCommand { get; }
        public ICommand ExportUsageReportCommand { get; }

        public async Task GenerateReportAsync()
        {
            var financeStats = await _dataService.GetFinancialStatsAsync(StartDate, EndDate);

            FinancialSeries = new ISeries[]
            {
                new LineSeries<decimal>
                {
                    Values = financeStats.Select(x => x.TotalCost).ToArray(),
                    Name = "Затраты",
                    Fill = null,
                    GeometrySize = 10,
                    Stroke = new SolidColorPaint(SKColors.CornflowerBlue) { StrokeThickness = 3 },
                    GeometryStroke = new SolidColorPaint(SKColors.CornflowerBlue) { StrokeThickness = 3 }
                }
            };

            FinancialXAxes = new Axis[] { new Axis { Labels = financeStats.Select(x => x.Date.ToString("dd.MM")).ToList(), Name = "Дата" } };

            var materialStats = await _dataService.GetTopMaterialsUsageAsync(StartDate, EndDate);

            TopMaterialsSeries = new ISeries[]
            {
                new ColumnSeries<int>
                {
                    Values = materialStats.Select(x => x.TotalQuantity).ToArray(),
                    Name = "Расход",
                    Fill = new SolidColorPaint(SKColors.IndianRed)
                }
            };

            TopMaterialsXAxes = new Axis[] { new Axis { Labels = materialStats.Select(x => x.MaterialName).ToList(), Name = "Материал", LabelsRotation = 15 } };
        }

        private async Task ExportSupplierReportAsync()
        {
            var data = await _dataService.GetSupplierReportAsync(StartDate, EndDate);
            if (!data.Any()) { _notificationService.ShowWarning("Нет данных за выбранный период"); return; }

            var dialog = new SaveFileDialog { Filter = "PDF файл (*.pdf)|*.pdf", FileName = $"Отчет_Поставщики_{DateTime.Now:yyyyMMdd}.pdf" };
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _pdfService.GenerateSupplierReport(data, dialog.FileName, StartDate, EndDate);
                    _notificationService.Show("PDF отчет успешно создан");
                }
                catch (Exception ex) { _notificationService.ShowError(ex.Message); }
            }
        }

        private async Task ExportProductReportAsync()
        {
            var data = await _dataService.GetProductCatalogReportAsync();
            var dialog = new SaveFileDialog { Filter = "PDF файл (*.pdf)|*.pdf", FileName = $"Каталог_Продукции_{DateTime.Now:yyyyMMdd}.pdf" };
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _pdfService.GenerateProductCatalog(data, dialog.FileName);
                    _notificationService.Show("PDF каталог успешно создан");
                }
                catch (Exception ex) { _notificationService.ShowError(ex.Message); }
            }
        }

        private async Task ExportUsageReportAsync()
        {
            var data = await _dataService.GetDetailedUsageReportAsync(StartDate, EndDate);
            if (!data.Any()) { _notificationService.ShowWarning("Нет данных за выбранный период"); return; }

            var dialog = new SaveFileDialog { Filter = "PDF файл (*.pdf)|*.pdf", FileName = $"Отчет_Расход_{DateTime.Now:yyyyMMdd}.pdf" };
            if (dialog.ShowDialog() == true)
            {
                try
                {
                    _pdfService.GenerateUsageReport(data, dialog.FileName, StartDate, EndDate);
                    _notificationService.Show("PDF отчет успешно создан");
                }
                catch (Exception ex) { _notificationService.ShowError(ex.Message); }
            }
        }
    }
}