using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IRestaurantAddressRepository
    {
        public Task<IEnumerable<RestaurantAddress>> GetAllAsync();
        public Task<RestaurantAddress?> GetByIdAsync(int id);
        public Task<RestaurantAddress> CreateAsync(RestaurantAddress restaurantAddress);
        public Task UpdateAsync(RestaurantAddress restaurantAddress);
        public Task DeleteAsync(RestaurantAddress restaurantAddress);
    }
}
