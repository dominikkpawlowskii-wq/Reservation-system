namespace Reservation.ViewModels
{
    public partial class ReservationsMyAccoutViewModel : BaseViewModel
    {
        public IReservationHttpClient ReservationHttpClient { get; set; }
        public ObservableCollection<ReservationInfo> AccountReservations { get; set; }
        [ObservableProperty]
        public partial AccountInfo AccountInfo { get; set; }
        public ReservationsMyAccoutViewModel(IReservationHttpClient reservationHttpClient, AccountInfo accountInfo)
        {
            Title = "Moje rezerwacje";
            AccountReservations = [];
            ReservationHttpClient = reservationHttpClient;
            AccountInfo = accountInfo;

        }
        public async Task AddReservationsToCollection()
        {
            if (AccountReservations.Count != 0)
                AccountReservations.Clear();

            var accountReservation = await ReservationHttpClient.GetAccountReservations(AccountInfo.Id);

            foreach (var r in accountReservation)
            {
                ReservationInfo reservationInfo = new()
                {
                    RestaurantTable = r.RestaurantTable,
                    DateReservation = r.DateReservation,
                    HourEndReservation = r.HourEndReservation,
                    HourStartReservation = r.HourStartReservation,
                    RestaurantTableId = r.RestaurantTableId,
                    AccountId = r.AccountId,
                    Price = r.Price,
                };
                reservationInfo.RestaurantTable.RestaurantAddress!.Restaurant!.RestaurantImageInfo = r.RestaurantTable.RestaurantAddress!.Restaurant!.RestaurantImages.FirstOrDefault()!;
                AccountReservations.Add(reservationInfo);
            }
        }
        [RelayCommand]
        public async Task GoToMyReservationDetailPage(ReservationInfo ReservationInfo)
        {
            await Shell.Current.GoToAsync(nameof(MyReservationDetailPage), true, new Dictionary<string, object>
            {
                {nameof(ReservationInfo), ReservationInfo},
            });
        }
    }
}
