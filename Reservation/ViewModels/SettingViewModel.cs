namespace Reservation.ViewModels
{
    public partial class SettingViewModel : BaseViewModel
    {
        [ObservableProperty]
        public partial bool IsToggled { get; set; }
        public SettingViewModel()
        {
            Title = "Ustawienia";
            IsToggled = Preferences.Get(nameof(IsToggled), false);
        }


        partial void OnIsToggledChanged(bool value)
        {
            Preferences.Set(nameof(IsToggled), value);

            ApplyTheme(value);
        }

        public static void ApplyTheme(bool value)
        {
            WeakReferenceMessenger.Default.Send<ApplyThemeMessage>(new ApplyThemeMessage(value));
        }
        
    }
}
