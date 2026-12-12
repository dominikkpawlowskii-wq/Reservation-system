namespace Reservation.Models
{
    public partial class RestaurantInfo : ObservableObject
    {
        [ObservableProperty]
        public partial string? Name { get; set; }
        [ObservableProperty]
        public partial string? OpeningTimes { get; set; }
        [ObservableProperty]
        public partial string? Description { get; set; }
        [ObservableProperty]
        public partial string? IconImage { get; set; }
        [ObservableProperty]
        public partial RestaurantAddressInfo? RestaurantAddressInfo { get; set; }
        [ObservableProperty]
        public partial RestaurantImageInfo RestaurantImageInfo{ get; set; }
        public ICollection<RestaurantImageInfo> RestaurantImages { get; set; } = [];
    }
}
