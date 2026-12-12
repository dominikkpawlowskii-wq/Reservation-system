namespace Infrastructure.Repositories
{
    public class RestaurantRepository(ReservationsContext reservationsContext) : IRestaurantRepository
    {
        public async Task<Restaurant> CreateAsync(Restaurant restaurant)
        {
            await reservationsContext.Restaurants.AddAsync(restaurant);
            await reservationsContext.SaveChangesAsync();
            return restaurant;
        }

        public async Task DeleteAsync(Restaurant restaurant)
        {
            reservationsContext.Restaurants.Remove(restaurant);
            await reservationsContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Restaurant>> GetAllAsync()
        {
            return await reservationsContext.Restaurants
                .Include(restaurant => restaurant.RestaurantImages)
                .Select(restaurant => new Restaurant
                {
                    Name = restaurant.Name,
                    OpeningTimes = restaurant.OpeningTimes,
                    Description = restaurant.Description,
                    IconImage = restaurant.IconImage,
                    RestaurantAddresses = restaurant.RestaurantAddresses.Select(restaurantAddress => new RestaurantAddress
                    {
                        Id = restaurantAddress.Id,
                        Street = restaurantAddress.Street,
                        ApartmentNumber = restaurantAddress.ApartmentNumber,
                        DefaultTimeReservation = restaurantAddress.DefaultTimeReservation,
                        City = restaurantAddress.City,
                        RestaurantId = restaurantAddress.RestaurantId,
                    }).ToList(),
                    RestaurantImages = restaurant.RestaurantImages,
                }
                )
                .AsSplitQuery()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Restaurant> GetByIdAsync(int id)
        {
            return await reservationsContext.Restaurants.AsNoTracking()
                .SingleOrDefaultAsync(restaurant => restaurant.Id == id) ?? new Restaurant();
        }

        public async Task<Restaurant> GetByNameAsync(string Name)
        {
            return await reservationsContext.Restaurants.AsNoTracking()
                .SingleOrDefaultAsync(restaurant => restaurant.Name == Name) ?? new Restaurant();
        }

        public async Task UpdateAsync(Restaurant restaurant)
        {
            reservationsContext.Restaurants.Update(restaurant);
            await reservationsContext.SaveChangesAsync();
        }
    }
}
