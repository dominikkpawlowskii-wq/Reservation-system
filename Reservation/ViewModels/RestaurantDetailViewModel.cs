namespace Reservation.ViewModels
{
    public partial class RestaurantDetailViewModel : BaseViewModel, IQueryAttributable
    {
        [ObservableProperty]
        public partial RestaurantInfo RestaurantInfo { get; set; }
        [ObservableProperty]
        public partial int CountImages {  get; set; }
   
        public RestaurantDetailViewModel()
        {
            Title = "Restauracja";
            RestaurantInfo = new();
        }
        [RelayCommand]
        private async Task GoToReservationPage()
        {
            await Shell.Current.GoToAsync(nameof(ReservationPage), true, new Dictionary<string, object>
            {
                {nameof(RestaurantInfo), RestaurantInfo! }
            });
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            RestaurantInfo = query[nameof(RestaurantInfo)] as RestaurantInfo ?? new RestaurantInfo();
            OnPropertyChanged(nameof(RestaurantInfo));
        }
        partial void OnRestaurantInfoChanged(RestaurantInfo value)
        {
            CountImages = value.RestaurantImages.Count;
        }
    }
}
