namespace Application.Interfaces
{
    public interface IRestaurantMapper
    {
        public Restaurant MapToModel(RestaurantDTO restaurantDTO);
        public RestaurantDTO MapToDTO(Restaurant restaurant);
        public RestaurantDetailsDTO MapToResDTO(Restaurant restaurant);
        public IEnumerable<RestaurantDTO> MapToDTO(IEnumerable<Restaurant> restaurants);
        public IEnumerable<RestaurantDetailsDTO> MapToResDTO(IEnumerable<Restaurant> restaurants);
    }
}
