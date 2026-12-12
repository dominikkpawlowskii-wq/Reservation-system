namespace Reservation.ViewModels
{
    public partial class SummaryViewModel : BaseViewModel, IQueryAttributable
    {
        [ObservableProperty]
        public partial AccountInfo AccountInfo { get; set; }
        [ObservableProperty]
        public partial RestaurantInfo? RestaurantInfo { get; set; }
        [ObservableProperty]
        public partial RestaurantImageInfo RestaurantImageInfo { get; set; }
        [ObservableProperty]
        [MaybeNull]
        public partial UserInput UserInput { get; set; }
        [ObservableProperty]
        [MaybeNull]
        public partial RestaurantTableInfo RestaurantTableInfo { get; set; }

        [ObservableProperty]
        public partial int PktForReservation { get; set; }
        [ObservableProperty]
        public partial int SumAllPkt { get; set; }
        public IReservationHttpClient? ReservationHttpClient { get; set; }
        public SummaryViewModel(IReservationHttpClient reservationService, AccountInfo accountInfo)
        {
            Title = "Podsumowanie";
            ReservationHttpClient = reservationService;
            AccountInfo = accountInfo;
            RestaurantInfo = new();
            RestaurantImageInfo = new();
            UserInput = new();
            RestaurantTableInfo = new();
        }

        [RelayCommand]
        private async Task InvokePayment()
        {
            if (IsBusy)
                return;

            try
            {
                IsBusy = true;

                ReservationDTO reservationDTO = new(AccountInfo.Id, RestaurantTableInfo!.Id, UserInput!.Date.ToString(), UserInput.Time.ToString(), UserInput.Time.Add(UserInput.Time.ToTimeSpan()).ToString(), RestaurantTableInfo.FeeForTable);

                ApiResponse<Order> result = await ReservationHttpClient!.CreateOrder(reservationDTO);

                AccountInfo.NumberOfPoints = SumAllPkt;

                if (result.StatusCode == 200 && result.Data.Status == OrderStatus.PayerActionRequired)
                {
                    var uri = result.Data.Links.SingleOrDefault(link => link.Rel == "payer-action")?.Href;

                    WeakReferenceMessenger.Default.Send<ReservationMessage>(new ReservationMessage((result.Data.Id, reservationDTO)));

                    await Launcher.OpenAsync(uri!);
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                IsBusy = false;
            }
        }

        public void SetNumberOfPoints(RestaurantTableInfo restaurantTableInfo)
        {
            if (restaurantTableInfo?.FeeForTable > 15.00m && restaurantTableInfo.FeeForTable < 25.00m)
            {
                PktForReservation = 100;
            }
            else if (restaurantTableInfo?.FeeForTable > 25.00m)
            {
                PktForReservation = 200;
            }

            SumAllPkt = AccountInfo.NumberOfPoints + PktForReservation;
        }

        partial void OnRestaurantInfoChanged(RestaurantInfo? value)
        {
            RestaurantImageInfo = value!.RestaurantImages.FirstOrDefault() ?? new();
        }
        partial void OnRestaurantTableInfoChanged(RestaurantTableInfo value)
        {
            SetNumberOfPoints(value);
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            RestaurantInfo = query[nameof(RestaurantInfo)] as RestaurantInfo;
            UserInput = query[nameof(UserInput)] as UserInput ?? new UserInput();
            RestaurantTableInfo = query[nameof(RestaurantTableInfo)] as RestaurantTableInfo;
            OnPropertyChanged(nameof(RestaurantInfo));
            OnPropertyChanged(nameof(UserInput));
            OnPropertyChanged(nameof(RestaurantTableInfo));
        }
    }
}
