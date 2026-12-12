namespace Infrastructure.Repositories
{
    public class RestaurantAddressRepository(ReservationsContext reservationsContext) : IRestaurantAddressRepository
    {
        public async Task<RestaurantAddress> CreateAsync(RestaurantAddress entity)
        {
            await reservationsContext.RestaurantAddresses.AddAsync(entity);
            await reservationsContext.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(RestaurantAddress entity)
        {
            reservationsContext.RestaurantAddresses.Remove(entity);
            await reservationsContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<RestaurantAddress>> GetAllAsync()
        {
            return await reservationsContext.RestaurantAddresses.AsNoTracking()
                .ToListAsync();
        }

        public Task<RestaurantAddress?> GetByIdAsync(int id)
        {
            return reservationsContext.RestaurantAddresses.AsNoTracking()
                .SingleOrDefaultAsync(account => account.Id == id);
        }

        public async Task UpdateAsync(RestaurantAddress entity)
        {
            reservationsContext.RestaurantAddresses.Update(entity);
            await reservationsContext.SaveChangesAsync();
        }
    }
}
