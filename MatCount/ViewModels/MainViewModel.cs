using System.Windows.Input;
using MaterialDesignThemes.Wpf;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;

namespace MatCount.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;
        private readonly ICalculationService _calculationService;
        private readonly IExportService _exportService;
        private readonly IPdfExportService _pdfExportService;
        private readonly INotificationService _notificationService;

        private ViewModelBase _currentViewModel;
        private ISnackbarMessageQueue _messageQueue;

        public MainViewModel(
            IDataService dataService,
            ICalculationService calculationService,
            IExportService exportService,
            IPdfExportService pdfExportService,
            INotificationService notificationService,
            ISnackbarMessageQueue messageQueue)
        {
            _dataService = dataService;
            _calculationService = calculationService;
            _exportService = exportService;
            _pdfExportService = pdfExportService;
            _notificationService = notificationService;
            _messageQueue = messageQueue;

            // По умолчанию открываем дашборд
            _currentViewModel = new DashboardViewModel(_dataService);

            NavigateToDashboardCommand = new RelayCommand(_ => CurrentViewModel = new DashboardViewModel(_dataService));
            NavigateToMaterialsCommand = new RelayCommand(_ => CurrentViewModel = new MaterialsViewModel(_dataService, _exportService, _notificationService));
            NavigateToProductsCommand = new RelayCommand(_ => CurrentViewModel = new ProductsViewModel(_dataService, _exportService, _notificationService));
            NavigateToOrdersCommand = new RelayCommand(_ => CurrentViewModel = new OrdersViewModel(_dataService, _exportService, _notificationService));

            NavigateToDeficitCommand = new RelayCommand(_ => CurrentViewModel = new DeficitViewModel(_calculationService, _exportService, _notificationService));

            NavigateToPurchaseCommand = new RelayCommand(_ => CurrentViewModel = new PurchaseViewModel(_dataService, _exportService, _notificationService));
            NavigateToMaterialUsageCommand = new RelayCommand(_ => CurrentViewModel = new MaterialUsageViewModel(_dataService, _exportService, _notificationService));
            NavigateToSuppliersCommand = new RelayCommand(_ => CurrentViewModel = new SuppliersViewModel(_dataService, _exportService, _notificationService));
            NavigateToDictionaryCommand = new RelayCommand(_ => CurrentViewModel = new DictionaryViewModel(_dataService, _notificationService));
            NavigateToReportsCommand = new RelayCommand(_ => CurrentViewModel = new ReportsViewModel(_dataService, _pdfExportService, _notificationService));
            NavigateToSettingsCommand = new RelayCommand(_ => CurrentViewModel = new SettingsViewModel(_notificationService));
        }

        public ViewModelBase CurrentViewModel
        {
            get => _currentViewModel;
            set => Set(ref _currentViewModel, value);
        }

        public ISnackbarMessageQueue MessageQueue
        {
            get => _messageQueue;
            set => Set(ref _messageQueue, value);
        }

        public ICommand NavigateToDashboardCommand { get; }
        public ICommand NavigateToMaterialsCommand { get; }
        public ICommand NavigateToProductsCommand { get; }
        public ICommand NavigateToOrdersCommand { get; }
        public ICommand NavigateToDeficitCommand { get; }
        public ICommand NavigateToPurchaseCommand { get; }
        public ICommand NavigateToMaterialUsageCommand { get; }
        public ICommand NavigateToSuppliersCommand { get; }
        public ICommand NavigateToDictionaryCommand { get; }
        public ICommand NavigateToReportsCommand { get; }
        public ICommand NavigateToSettingsCommand { get; }
    }
}