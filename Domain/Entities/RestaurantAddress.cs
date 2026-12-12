namespace Domain.Entities
{
    public class RestaurantAddress
    {
        public int Id { get; set; }
        public string? Street { get; set; }
        public string? City { get; set; }
        public int ApartmentNumber { get; set; }
        public TimeOnly DefaultTimeReservation { get; set; }
        public int RestaurantId { get; set; }
        public Restaurant? Restaurant { get; set; }
        [JsonIgnore]
        public ICollection<RestaurantTable> RestaurantTables { get; set; } = [];
    }
}
