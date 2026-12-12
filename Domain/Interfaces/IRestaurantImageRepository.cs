using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IRestaurantImageRepository
    {
        public Task<IEnumerable<RestaurantImage>> GetAllAsync();
        public Task<RestaurantImage?> GetByIdAsync(int id);
        public Task<RestaurantImage> CreateAsync(RestaurantImage restaurantImage);
        public Task UpdateAsync(RestaurantImage restaurantImage);
        public Task DeleteAsync(RestaurantImage restaurantImage);
    }
}
