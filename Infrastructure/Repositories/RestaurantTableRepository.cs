namespace Infrastructure.Repositories
{
    public class RestaurantTableRepository(ReservationsContext reservationsContext) : IRestaurantTableRepository
    {
        public async Task<RestaurantTable?> CreateAsync(RestaurantTable entity)
        {
            await reservationsContext.RestaurantTables.AddAsync(entity);
            await reservationsContext.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(RestaurantTable entity)
        {
            reservationsContext.RestaurantTables.Remove(entity);
            await reservationsContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<RestaurantTable>> GetAllAsync()
        {
            return await reservationsContext.RestaurantTables.AsNoTracking()
                .ToListAsync();
        }

        public async Task<RestaurantTable?> GetByIdAsync(int id)
        {
            return await reservationsContext.RestaurantTables.AsNoTracking()
                .SingleOrDefaultAsync(restaurantTable => restaurantTable.Id==id);
        }

        public async Task<RestaurantTable?> GetByIdAsync(int numberPlace, int id)
        {
            return await reservationsContext.RestaurantTables.AsNoTracking()
                .SingleOrDefaultAsync(restaurantTable => restaurantTable.NumberPlace == numberPlace
            && restaurantTable.RestaurantAddressId == id);
        }

        public async Task UpdateAsync(RestaurantTable entity)
        {
            reservationsContext.RestaurantTables.Update(entity);
            await reservationsContext.SaveChangesAsync();
        }
    }
}
