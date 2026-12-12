using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IReservationRepository
    {
        public Task<IEnumerable<Reservation>> GetAllAsync();
        public Task<IEnumerable<Reservation>> GetAllByIdAsync(int id);
        public Task<Reservation> GetAsync(Reservation reservation);
        public Task<Reservation> GetAsync(string date, int tableId);
        public Task<Reservation> CreateAsync(Reservation reservation);
        public Task UpdateAsync(Reservation reservation);
        public Task DeleteAsync(Reservation reservation);
    }
}
