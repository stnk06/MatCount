using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using MatCount.Models;
using MatCount.Services.Interfaces;
using MatCount.ViewModels.Base;

namespace MatCount.ViewModels
{
    public class AddOrderViewModel : ViewModelBase
    {
        private readonly IDataService _dataService;

        private ObservableCollection<MarketPlace> _marketPlaces;

        private DateTime _date = DateTime.Today;
        private MarketPlace? _selectedMarketPlace;

        public AddOrderViewModel(IDataService dataService)
        {
            _dataService = dataService;
            _marketPlaces = new ObservableCollection<MarketPlace>();

            SaveCommand = new RelayCommand(async p => await SaveAsync(p), _ => CanSave());

            LoadDictionaries();
        }

        public DateTime Date
        {
            get => _date;
            set => Set(ref _date, value);
        }

        public ObservableCollection<MarketPlace> MarketPlaces
        {
            get => _marketPlaces;
            set => Set(ref _marketPlaces, value);
        }

        public MarketPlace? SelectedMarketPlace
        {
            get => _selectedMarketPlace;
            set => Set(ref _selectedMarketPlace, value);
        }

        public ICommand SaveCommand { get; }

        private async void LoadDictionaries()
        {
            var mps = await _dataService.GetMarketPlacesAsync();
            MarketPlaces = new ObservableCollection<MarketPlace>(mps);
        }

        private bool CanSave()
        {
            return SelectedMarketPlace != null;
        }

        private async Task SaveAsync(object? parameter)
        {
            var order = new Order
            {
                Date = Date,
                MarketPlaceId = SelectedMarketPlace!.Id,
                Execution = false
            };

            await _dataService.AddOrderAsync(order);

            if (parameter is Window window)
            {
                window.DialogResult = true;
                window.Close();
            }
        }
    }
}