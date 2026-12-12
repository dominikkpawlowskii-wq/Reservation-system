namespace Reservation.ViewModels
{
    public partial class ProfilViewModel : BaseViewModel
    {
        [ObservableProperty]
        public partial AccountInfo AccountInfo { get; set; }
        public ProfilViewModel(AccountInfo accountInfo)
        {
            Title = "Profil";
            AccountInfo = accountInfo;
        }

        [RelayCommand]
        private async Task LoginOut()
        {
            await Shell.Current.GoToAsync($"//{nameof(TitlePage)}", true);
        }

        [RelayCommand]
        private async Task GoToAboutPage()
        {
            await Shell.Current.GoToAsync(nameof(AboutPage), true);
        }
        [RelayCommand]
        private async Task GoToSettingPage()
        {
            await Shell.Current.GoToAsync(nameof(SettingPage), true);
        }
        [RelayCommand]
        private async Task GoToMyDataPage()
        {
            await Shell.Current.GoToAsync(nameof(MyDataPage), true);
        }

    }
}
