using System.Text.Json.Serialization;

namespace Domain.Entities
{
    public class RestaurantTable
    {
        public int Id { get; set; }
        public int NumberPlace { get; set; }
        public int RestaurantAddressId { get; set; }
        public RestaurantAddress? RestaurantAddress { get; set; }
        public int IsEnabled { get; set; }
        public decimal FeeForTable { get; set; }
        [JsonIgnore]
        public ICollection<Reservation> Reservations { get; set; } = [];
    }
}
