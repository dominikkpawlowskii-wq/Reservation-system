namespace Reservation.ViewModels
{
    public partial class MyDataViewModel(AccountInfo accountInfo) : BaseViewModel
    {
        [ObservableProperty]
        public partial AccountInfo AccountInfo { get; set; } = accountInfo;

    }
}
