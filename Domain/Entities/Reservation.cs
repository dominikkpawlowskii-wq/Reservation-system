namespace Domain.Entities
{
    [PrimaryKey(nameof(RestaurantTableId), nameof(DateReservation), nameof(HourStartReservation), nameof(HourEndReservation))]
    public class Reservation
    {
        public int AccountId { get; set; }
        public Account? Account { get; set; }
        public int RestaurantTableId { get; set; }
        public RestaurantTable? RestaurantTable { get; set; }
        public string? DateReservation { get; set; }
        public string? HourStartReservation { get; set; }
        public string? HourEndReservation { get; set; }
        public decimal Price { get; set; }
    }
}
