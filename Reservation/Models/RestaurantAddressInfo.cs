namespace Reservation.Models
{
    public partial class RestaurantAddressInfo : ObservableObject
    {
        [ObservableProperty]
        public partial int Id { get; set; }
        [ObservableProperty]
        public partial string? Street { get; set; }
        [ObservableProperty]
        public partial string? City { get; set; }
        [ObservableProperty]
        public partial int ApartmentNumber { get; set; }
        [ObservableProperty]
        public partial string? DefaultTimeReservation { get; set; }
        [ObservableProperty]
        public partial int RestaurantId { get; set; }
        [ObservableProperty]
        public partial RestaurantInfo? Restaurant { get; set; }

        public string FullAddress => Street + " " + ApartmentNumber + " " + City;
    }
}
