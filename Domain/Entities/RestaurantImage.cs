namespace Domain.Entities
{
    public class RestaurantImage
    {
        public int Id { get; set; }
        public string? Image { get; set; }
        public int RestaurantId { get; set; }
        [JsonIgnore]
        public Restaurant? Restaurant { get; set; }
    }
}
