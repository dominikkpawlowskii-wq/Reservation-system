
namespace Application.Interfaces
{
    public interface IRestaurantTableService
    {
        public Task<RestaurantTableDTO> AddRestaurantTableAsync(RestaurantTableDTO restaurantTableRequest);
        public Task<IEnumerable<RestaurantTableDTO>> GetAllRestaurantsTableAsync();
        public Task<RestaurantTableDTO> GetRestaurantTableAsync(int id);
        public Task<RestaurantTableDTO> GetRestaurantTableAsync(int numberPlace, int id);
        public Task UpdateRestaurantTableAsync(RestaurantTableDTO RestaurantTableDTO);
        public Task DeleteRestaurantTableAsync(int id);
    }
}
