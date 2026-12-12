namespace Application.Interfaces
{
    public interface IRestaurantImageService
    {
        public Task<RestaurantImageDTO> AddRestaurantImageAsync(RestaurantImageDTO restaurantImageDTO);
        public Task<IEnumerable<RestaurantImageDTO>> GetAllRestaurantImagesAsync();
        public Task<RestaurantImageDTO> GetRestaurantImageAsync(int id);
        public Task UpdateRestaurantImageAsync(RestaurantImageDTO restaurantImageDTO);
        public Task DeleteRestaurantImageAsync(int id);
    }
}
