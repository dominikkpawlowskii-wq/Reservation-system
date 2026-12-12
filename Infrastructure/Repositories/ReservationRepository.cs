namespace Infrastructure.Repositories
{
    public class ReservationRepository(ReservationsContext reservationsContext) : 
        IReservationRepository
    {
        public async Task<Reservation> CreateAsync(Reservation entity)
        {
            await reservationsContext.Reservations.AddAsync(entity);
            await reservationsContext.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(Reservation reservation)
        {
            reservationsContext.Reservations.Remove(reservation);
            await reservationsContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Reservation>> GetAllAsync()
        {
            return await reservationsContext.Reservations.AsNoTracking()
                .ToListAsync(); 
        }

        public async Task<IEnumerable<Reservation>> GetAllByIdAsync(int id)
        {
            var reservations = await reservationsContext.Reservations
                                    .AsNoTracking()
                                    .Include(reservations => reservations.RestaurantTable)
                                    .ThenInclude(restaurantTable => restaurantTable!.RestaurantAddress)
                                    .ThenInclude(RestaurantAddress => RestaurantAddress!.Restaurant)
                                    .ThenInclude(restaurant => restaurant!.RestaurantImages.Take(1))
                                    .AsSplitQuery()
                                    .Where(reservation => reservation.AccountId == id)
                                    .AsNoTracking()
                                    .ToListAsync();
            return reservations;
        }

        public async Task<Reservation> GetAsync(Reservation reservation)
        {
            return await reservationsContext.Reservations.AsNoTracking()
                .SingleOrDefaultAsync(reserv => reserv.AccountId == reservation.AccountId
            && reserv.RestaurantTableId == reservation.RestaurantTableId && reserv.HourStartReservation == reservation.HourStartReservation) ?? new Reservation();
        }

        public async Task<Reservation> GetAsync(string date, int tableId)
        {
            return await reservationsContext.Reservations.AsNoTracking()
                .SingleOrDefaultAsync(reservation => reservation.DateReservation == date
            && reservation.RestaurantTableId == tableId) ?? new Reservation();
        }

        public async Task UpdateAsync(Reservation entity)
        {
            reservationsContext.Reservations.Update(entity);
            await reservationsContext.SaveChangesAsync();
        }
    }
}
