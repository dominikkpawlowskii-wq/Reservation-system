using System.Text.Json.Serialization;

namespace Domain.Entities
{
    public class Restaurant
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public string? OpeningTimes { get; set; }

        public string? Description { get; set; }

        public string? IconImage { get; set; }
        [JsonIgnore]
        public ICollection<RestaurantAddress> RestaurantAddresses { get; set; } = [];
        public ICollection<RestaurantImage> RestaurantImages { get; set; } = [];

    }
}
