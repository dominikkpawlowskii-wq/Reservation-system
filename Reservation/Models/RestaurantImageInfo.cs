namespace Reservation.Models
{
    public partial class RestaurantImageInfo : ObservableObject
    {
        [ObservableProperty]
        public partial int Id { get; set; }
        [ObservableProperty]
        public partial string? Image { get; set; }
        [ObservableProperty]
        public partial int RestaurantId { get; set; }
    }
}
