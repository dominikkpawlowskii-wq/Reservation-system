using Reservation.Interfaces;
using Reservation.Messages;
using Reservation.Models;

namespace Reservation
{
    public partial class App : Application, IRecipient<ReservationMessage>
        , IRecipient<ApplyThemeMessage>
    {
        public (string OrderId, ReservationDTO reservation) ReservationTuple { get; set; }
        public IReservationHttpClient ReservationHttpClient { get; set; }
        public AccountInfo AccountInfo { get; set; }

        public App(IReservationHttpClient reservationService, AccountInfo accountInfo)
        {
            InitializeComponent();

            bool Istoggled = Preferences.Get("IsToggled", false);
            ApplyTheme(Istoggled);

            ReservationHttpClient = reservationService;
            AccountInfo = accountInfo;
            WeakReferenceMessenger.Default.RegisterAll(this);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        public static void ApplyTheme(bool isDark)
        {
            ICollection<ResourceDictionary> mergedDictioneries = Current!.Resources.MergedDictionaries;
            if (mergedDictioneries != null)
            {
                var existingTheme = mergedDictioneries.FirstOrDefault(d => d is DarkTheme || d is LightTheme);

                if (existingTheme != null)
                {
                    mergedDictioneries.Remove(existingTheme);
                }
                mergedDictioneries.Add(isDark ? new DarkTheme() : new LightTheme());
            }
        }
        protected async override void OnAppLinkRequestReceived(Uri uri)
        {
            base.OnAppLinkRequestReceived(uri);

            if (uri.Scheme == "https" && uri.Host == "myapp" && uri.Segments.Last() == "Cancel/")
            {
                await Shell.Current.DisplayAlertAsync("Rezerwacja nieudana", "Nie udało sie zarezerwować stolika! Spróbuj ponownie", "Ok");
            }
            else if (uri.Scheme == "https" && uri.Host == "myapp" && uri.Segments.Last() == "Capture/")
            {
                var resultCapture = await ReservationHttpClient.CaptureOrder(ReservationTuple.OrderId);

                if (resultCapture.Data.Status == OrderStatus.Completed)
                {
                    await Task.WhenAll(ReservationHttpClient.CreateReservation(ReservationTuple.reservation), ReservationHttpClient.UpdateAccountPoints(new AccountDTO(AccountInfo.Id, AccountInfo.FirstName!, AccountInfo.LastName!, AccountInfo.Telephone!, AccountInfo.Email!, AccountInfo.NumberOfPoints)));
                    await Shell.Current.DisplayAlertAsync("Rezerwacja powiodła się!", "Udało się dokonać rezerwacji! Możesz zobaczyc rezerwacje w zakładce rezerwacje", "Ok");
                    await Shell.Current.GoToAsync("//mainApp/search", true);
                }
            }
        }

        public void Receive(ReservationMessage message)
        {
            ReservationTuple = message.Value;
        }

        public void Receive(ApplyThemeMessage message)
        {
                ICollection<ResourceDictionary> mergedDictioneries = Application.Current!.Resources.MergedDictionaries;
                if (mergedDictioneries != null)
                {
                    var existingTheme = mergedDictioneries.SingleOrDefault(d => d is DarkTheme || d is LightTheme);

                    if (existingTheme != null)
                    {
                        mergedDictioneries.Remove(existingTheme);
                    }
                    mergedDictioneries.Add(message.Value ? new DarkTheme() : new LightTheme());
            }
        }
    }
}