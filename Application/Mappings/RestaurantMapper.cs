namespace Application.Mappings
{
    public class RestaurantMapper : IRestaurantMapper
    {
        public RestaurantDTO MapToDTO(Restaurant restaurant)
        {
            return new RestaurantDTO(restaurant.Id, restaurant.Name ?? "", restaurant.OpeningTimes ?? "", restaurant.Description ?? "", restaurant.IconImage ?? "");
        }

        public IEnumerable<RestaurantDTO> MapToDTO(IEnumerable<Restaurant> restaurants)
        {
            ICollection<RestaurantDTO> restaurantsDTO = [];

            foreach (var restaurant in restaurants)
            {
                RestaurantDTO restaurantDTO = MapToDTO(restaurant);

                restaurantsDTO.Add(restaurantDTO);
            }
            return restaurantsDTO;
        }

        public Restaurant MapToModel(RestaurantDTO restaurantDTO)
        {
            return new Restaurant
            {
                Id = restaurantDTO.Id,
                Description = restaurantDTO.Description,
                IconImage = restaurantDTO.IconImage,
                Name = restaurantDTO.Name,
                OpeningTimes = restaurantDTO.OpeningTimes,
            };
        }

        public IEnumerable<RestaurantDetailsDTO> MapToResDTO(IEnumerable<Restaurant> restaurants)
        {
            ICollection<RestaurantDetailsDTO> restaurantDetailsDTO = [];

            foreach(var restaurant in restaurants)
            {
                RestaurantDetailsDTO restaurantDetailDTO = MapToResDTO(restaurant);

                restaurantDetailsDTO.Add(restaurantDetailDTO);
            }

            return restaurantDetailsDTO;
        }

        public RestaurantDetailsDTO MapToResDTO(Restaurant restaurant)
        {
            return new RestaurantDetailsDTO(restaurant.Name ?? "", restaurant.OpeningTimes ?? "", restaurant.Description ?? "", restaurant.IconImage ?? "", restaurant.RestaurantAddresses, restaurant.RestaurantImages);
        }
        
    }
}
