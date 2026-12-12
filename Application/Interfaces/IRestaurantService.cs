namespace Application.Interfaces
{
    public interface IRestaurantService
    {
        public Task<RestaurantDTO> AddRestaurantAsync(RestaurantDTO restaurantDTO);
        public Task<IEnumerable<RestaurantDetailsDTO>> GetAllRestaurantAsync();
        public Task<RestaurantDTO> GetRestaurantAsync(int id);
        public Task UpdateRestaurantAsync(RestaurantDTO restaurantDTO);
        public Task DeleteRestaurantAsync(int id);
    }
}
