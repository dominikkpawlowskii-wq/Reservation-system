namespace Reservation.Models
{
    public partial class RestaurantTableInfo : ObservableObject
    {
        [ObservableProperty]
        public partial int Id { get; set; }
        [ObservableProperty]
        public partial int NumberPlace { get; set; }
        [ObservableProperty]
        public partial int RestaurantAddressId { get; set; }
        [ObservableProperty]
        public partial RestaurantAddressInfo? RestaurantAddress { get; set; }
        [ObservableProperty]
        public partial int IsEnabled { get; set; }
        [ObservableProperty]
        public partial decimal FeeForTable { get; set; }
    }
}
