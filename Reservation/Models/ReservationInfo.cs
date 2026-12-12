namespace Reservation.Models
{
    public partial class ReservationInfo : ObservableObject
    {
        [ObservableProperty]
        public partial int AccountId { get; set; }
        [ObservableProperty]
        public partial int RestaurantTableId { get; set; }
        [ObservableProperty]
        public partial RestaurantTableInfo? RestaurantTable { get; set; }
        [ObservableProperty]
        public partial string? DateReservation { get; set; }
        [ObservableProperty]
        public partial string? HourStartReservation { get; set; }
        [ObservableProperty]
        public partial string? HourEndReservation { get; set; }
        [ObservableProperty]
        public partial decimal Price { get; set; }
    }
}
