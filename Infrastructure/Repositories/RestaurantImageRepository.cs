
namespace Infrastructure.Repositories
{
    public class RestaurantImageRepository(ReservationsContext reservationsContext) : IRestaurantImageRepository
    {
        public async Task<RestaurantImage> CreateAsync(RestaurantImage entity)
        {
            await reservationsContext.RestaurantImages.AddAsync(entity);
            await reservationsContext.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(RestaurantImage entity)
        {
            reservationsContext.RestaurantImages.Remove(entity);
            await reservationsContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<RestaurantImage>> GetAllAsync()
        {
            return await reservationsContext.RestaurantImages.AsNoTracking()
                .ToListAsync();
        }

        public Task<RestaurantImage?> GetByIdAsync(int id)
        {
            return reservationsContext.RestaurantImages.AsNoTracking()
                .SingleOrDefaultAsync(restautantImage => restautantImage.Id == id);
        }

        public async Task UpdateAsync(RestaurantImage entity)
        {
            reservationsContext.RestaurantImages.Update(entity);
            await reservationsContext.SaveChangesAsync();
        }
    }
}
