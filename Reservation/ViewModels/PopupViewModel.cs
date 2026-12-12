namespace Reservation.ViewModels
{
    public partial class PopupViewModel(IPopupService popupService, AccountInfo accountInfo) : BaseViewModel
    {
        [ObservableProperty]
        public partial AccountInfo AccountInfo { get; set; } = accountInfo;
        private readonly IPopupService? _popupService = popupService;

        [RelayCommand]
        private async Task GoToSettingPage()
        {
            await _popupService!.ClosePopupAsync(Shell.Current);
            await Shell.Current.GoToAsync("..", true);
        }
    }
}
