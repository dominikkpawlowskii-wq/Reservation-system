using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IRestaurantRepository
    {
        public Task<IEnumerable<Restaurant>> GetAllAsync();
        public Task<Restaurant> GetByIdAsync(int id);
        public Task<Restaurant> GetByNameAsync(string Name);
        public Task<Restaurant> CreateAsync(Restaurant restaurant);
        public Task UpdateAsync(Restaurant restaurant);
        public Task DeleteAsync(Restaurant restaurant);
    }
}
