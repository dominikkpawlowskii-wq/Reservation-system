namespace Reservation.ViewModels
{
    public partial class MyReservationDetailViewModel : BaseViewModel, IQueryAttributable
    {
        [ObservableProperty]
        public partial AccountInfo AccountInfo { get; set; }
        public IReservationHttpClient HttpClient { get; set; }
        [ObservableProperty]
        public partial ReservationInfo? ReservationInfo {  get; set; }
        [ObservableProperty]
        public partial int Index { get; set; }
        [ObservableProperty]
        public partial DateTime Date { get; set; }
        [ObservableProperty]
        public partial TimeSpan Time { get; set; }
        public List<string> NumberOfPersons { get; set; }
        public MyReservationDetailViewModel(IReservationHttpClient httpClient, AccountInfo accountInfo)
        {
            Title = "Szczegóły rezerwacji";
            Index = 0;
            Date = DateTime.Now;
            Time = Date.TimeOfDay;

            NumberOfPersons = [];
            AddNumberOfPersons();

            HttpClient = httpClient;
            AccountInfo = accountInfo;
            ReservationInfo = new();
        }



        private void AddNumberOfPersons()
        {
            if (NumberOfPersons.Count != 0)
                NumberOfPersons.Clear();

            for (int i = 0; i < 10; i++)
            {
                if (i == 0)
                {
                    string temp = $"{i + 1} osoba";
                    NumberOfPersons.Add(temp);
                }
                else if (i > 0 && i < 4)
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
        [RelayCommand]
        private async Task RemoveReservation()
        {
            bool answer = await Shell.Current.DisplayAlertAsync("Potwierdzenie", "Na pewno chcesz anulować rezerwacje?", "TAK", "NIE");
            if (!answer)
            {
                return;
            }
                await HttpClient.DeleteReservation(new ReservationDTO(AccountInfo.Id, ReservationInfo!.RestaurantTableId, ReservationInfo.DateReservation!, ReservationInfo.HourStartReservation!, ReservationInfo.HourEndReservation!, ReservationInfo.Price));
                await Shell.Current.GoToAsync("..", true);

            
        }
        [RelayCommand]
        private async Task UpdateReservation()
        {
            bool answer = await Shell.Current.DisplayAlertAsync("Potwierdzenie", "Na pewno chcesz zmienic godzine lub czas rezerwacji?", "TAK", "NIE");

            if(!answer)
            {
                return;
            }
            await HttpClient.UpdateReservation(new ReservationDTO(AccountInfo.Id, ReservationInfo!.RestaurantTableId, DateOnly.FromDateTime(Date).ToString(), Time.ToString(), Time.Add(TimeSpan.TryParse(ReservationInfo.RestaurantTable!.RestaurantAddress!.DefaultTimeReservation, out TimeSpan result) ? result : new TimeSpan(0, 0, 0)).ToString(), ReservationInfo.Price));
            await Shell.Current.GoToAsync("..", true);
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            ReservationInfo = query[nameof(ReservationInfo)] as ReservationInfo;
            OnPropertyChanged(nameof(ReservationInfo));
        }
    }
}
