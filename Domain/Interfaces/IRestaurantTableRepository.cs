using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IRestaurantTableRepository
    {
        public Task<IEnumerable<RestaurantTable>> GetAllAsync();
        public Task<RestaurantTable?> GetByIdAsync(int id);
        public Task<RestaurantTable?> GetByIdAsync(int numberPlace, int id);
        public Task<RestaurantTable?> CreateAsync(RestaurantTable restaurantTable);
        public Task UpdateAsync(RestaurantTable restaurantTable);
        public Task DeleteAsync(RestaurantTable restaurantTable);
    }
}
