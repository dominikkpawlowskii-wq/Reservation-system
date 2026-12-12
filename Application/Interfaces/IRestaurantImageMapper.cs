namespace Application.Interfaces
{
    public interface IRestaurantImageMapper
    {
        public RestaurantImageDTO MapToDTO(RestaurantImage restaurantImage);
        public RestaurantImage MapToModel(RestaurantImageDTO restaurantImageDTO);
        public IEnumerable<RestaurantImageDTO> MapToDTO(IEnumerable<RestaurantImage> restaurantImages);
    }
}
