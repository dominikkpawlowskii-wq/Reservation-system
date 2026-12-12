namespace Reservation.ViewModels
{
    public partial class AboutViewModel : BaseViewModel
    {
        [ObservableProperty]
        public partial string Description { get; set; }
        [ObservableProperty]
        public partial string ApplicationVersion { get; set; }
        [ObservableProperty]
        public partial string PhoneModel { get; set; }
        [ObservableProperty]
        public partial string AndroidVersion { get; set; }
        public AboutViewModel()
        {
            Title = "O aplikacji";
            Description = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Aliquam nec mattis nulla, id dignissim ex. Phasellus euismod risus tellus. Vivamus vestibulum egestas ultricies. Cras sit amet augue id nisl pellentesque ultricies. Mauris id enim et eros suscipit mattis. Etiam in lacus ex. Phasellus id vehicula lectus. Etiam maximus nibh non ante dignissim tincidunt. Fusce magna lacus, efficitur eget fringilla nec, hendrerit eget lectus. Aliquam erat volutpat. Donec auctor, ante id fringilla faucibus, sapien leo euismod enim, vel vehicula felis est non nisl. Praesent ornare molestie efficitur. Pellentesque vitae ultricies purus, a aliquet tellus.";
            ApplicationVersion = AppInfo.VersionString;
            PhoneModel = DeviceInfo.Manufacturer + " " + DeviceInfo.Current.Model;
            AndroidVersion = DeviceInfo.Current.Platform + " " + DeviceInfo.Current.VersionString;
        }
    }
}
