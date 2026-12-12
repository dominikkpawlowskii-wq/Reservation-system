namespace Reservation.ViewModels
{
    public partial class SearchViewModel : BaseViewModel
    {
        [ObservableProperty]
        public partial string? TextFiltr {  get; set; }
        [ObservableProperty]
        public partial int SelectedIndex {  get; set; }

        public ObservableCollection<RestaurantInfo> Restaurants { get; set; }
        public ObservableCollection<RestaurantInfo> FiltrRestaurant { get; set; }
        public List<string> NumberOfPersons { get; set; }
        public IReservationHttpClient ReservationHttpClient { get; set; }

        public SearchViewModel(IReservationHttpClient reservationService)
        {
            Restaurants = [];
            NumberOfPersons = [];
            FiltrRestaurant = [];
            SelectedIndex = 0;
            Title = "ZnajdzStolik.pl";
            ReservationHttpClient = reservationService;

            AddNumberOfPersons();
        }

        public async Task LoadRestaurants()
        {
           if(IsBusy)
            {
                return;
            }

           try
            {
                IsBusy = true;
                ClearList();

                var restaurants = await ReservationHttpClient.GetAllRestaurants();

                foreach (var r in restaurants)
                {
                    var restaurantAddress = r.RestaurantAddresses.SingleOrDefault() ?? new RestaurantAddressInfo();

                    RestaurantInfo restaurantInfo = new()
                    {
                        Name = r.Name,
                        Description = r.Description,
                        IconImage = r.IconImage,
                        OpeningTimes = r.OpeningTimes,
                        RestaurantAddressInfo = new()
                        {
                            Id = restaurantAddress.Id,
                            DefaultTimeReservation  = restaurantAddress.DefaultTimeReservation,
                            ApartmentNumber = restaurantAddress.ApartmentNumber,
                            RestaurantId = restaurantAddress.RestaurantId,
                            City = restaurantAddress.City,
                            Street = restaurantAddress.Street
                        },
                        RestaurantImages = r.RestaurantImages
                        
                    };
                    Restaurants.Add(restaurantInfo);
                    FiltrRestaurant.Add(restaurantInfo);
                }
            }
            catch(Exception)
            {
                await Shell.Current.DisplayAlertAsync("Nie powiodło się", "Coś poszło nie tak!", "ok");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ClearList()
        {
            if (Restaurants.Count != 0)
                Restaurants.Clear();
            if (FiltrRestaurant.Count != 0)
                FiltrRestaurant.Clear();
        }
        [RelayCommand]
        private async Task ReloadList()
        {
            await LoadRestaurants();
        }

        [RelayCommand]
        private async Task GoToRestaurantDetailPage(RestaurantInfo RestaurantInfo)
        {
            await Shell.Current.GoToAsync(nameof(RestaurantDetailPage), true, new Dictionary<string, object>
            {
                {nameof(RestaurantInfo),RestaurantInfo }
            });
        }

        private void AddNumberOfPersons()
        {
            if (NumberOfPersons.Count != 0)
                NumberOfPersons.Clear();

            for (int i = 0; i < 10; i++)
            {
                if(i == 0)
                {
                    string temp = $"{i + 1} osoba";
                    NumberOfPersons.Add(temp);
                }
                else if(i > 0 && i < 4)
                {
                    string temp = $"{i + 1} osoby";
                    NumberOfPersons.Add(temp);
                }
                else
                {
                    string temp = $"{i + 1} osób";
                    NumberOfPersons.Add(temp);
                }
            }
        }

        partial void OnSelectedIndexChanged(int value)
        {
            Preferences.Set("index", value - value);
        }

        partial void OnTextFiltrChanged(string? oldValue, string? newValue)
        {
                FiltrRestaurant!.Clear();

                var filtered = string.IsNullOrEmpty(newValue)
                ? Restaurants
                : (from r in Restaurants
                   where r.RestaurantAddressInfo!.City!.Contains(newValue)
                   select r);

                foreach (var data in filtered)
                    FiltrRestaurant.Add(data);

            WeakReferenceMessenger.Default.Send<RestaurantsMessage>(new RestaurantsMessage(FiltrRestaurant));
        }

    }
}
