namespace Reservation.ViewModels
{
    public partial class ReservationViewModel : BaseViewModel, IQueryAttributable
    {
        public IReservationHttpClient ReservationHttpClient { get; set; }
        [ObservableProperty]
        public partial RestaurantInfo? RestaurantInfo { get; set; }
        public UserInput UserInput { get; set; }
        [ObservableProperty]
        public partial int Index { get; set; }
        [ObservableProperty]
        public partial TimeSpan Time { get; set; }
        [ObservableProperty]
        public partial DateTime Date { get; set; }
        [ObservableProperty]
        public partial string? NumberPersons { get; set; }
        public List<string>? NumberOfPersons { get; set; }


        public ReservationViewModel(IReservationHttpClient reservationHttpClient, UserInput userInput)
        {
            Index = 0;
            Date = DateTime.Now;
            Time = Date.TimeOfDay;
            UserInput = userInput;
            RestaurantInfo = new();

            Title = "Rezerwacja";
            NumberOfPersons = [];
            AddNumberOfPersons();
            ReservationHttpClient = reservationHttpClient;
        }


        private void AddNumberOfPersons()
        {
            if (NumberOfPersons?.Count != 0)
                NumberOfPersons?.Clear();

            for (int i = 0; i < 10; i++)
            {
                if (i == 0)
                {
                    string temp = $"{i + 1} osoba";
                    NumberOfPersons?.Add(temp);
                }
                else if (i > 0 && i < 4)
                {
                    string temp = $"{i + 1} osoby";
                    NumberOfPersons?.Add(temp);
                }
                else
                {
                    string temp = $"{i + 1} osób";
                    NumberOfPersons?.Add(temp);
                }
            }
        }

        [RelayCommand]
        private async Task GoToSummaryReservationPage()
        {
            if (RestaurantInfo != null)
            {
                UserInput.Time = TimeOnly.FromTimeSpan(Time);

                UserInput.Date = DateOnly.FromDateTime(Date);

                UserInput.NumberPlace = int.TryParse(NumberPersons.AsSpan(0, 1), out int result) ? result : 0;


                var restaurantTable = await ReservationHttpClient.GetRestaurantTable(UserInput.NumberPlace, RestaurantInfo!.RestaurantAddressInfo!.Id);

                RestaurantTableInfo RestaurantTableInfo = new()
                {
                    Id = restaurantTable.Id,
                    IsEnabled = restaurantTable.IsEnabled,
                    RestaurantAddressId = restaurantTable.RestaurantAddressId,
                    FeeForTable = restaurantTable.FeeForTable,
                    NumberPlace = restaurantTable.NumberPlace,
                };

                await Shell.Current.GoToAsync(nameof(SummaryReservationPage), true, new Dictionary<string, object>
                {
                    {nameof(RestaurantInfo), RestaurantInfo},
                    {nameof(RestaurantTableInfo), RestaurantTableInfo},
                    {nameof(UserInput), UserInput}
                });
            }
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            RestaurantInfo = query[nameof(RestaurantInfo)] as RestaurantInfo;

            OnPropertyChanged(nameof(RestaurantInfo));
        }

    }
}
