namespace Application.Interfaces
{
    public interface IReservationService
    {
        public Task<ReservationDTO> AddReservationAsync(ReservationDTO reservationDTO);
        public Task<IEnumerable<ReservationDTO>> GetAllReservationsAsync();
        public Task<ReservationDTO> GetReservationAsync(ReservationDTO reservationDTO);
        public Task<IEnumerable<ReservationForAccountDTO>> GetReservationsForAccountAsync(int id);
        public Task DeleteReservationAsync(string date,  int tableId);
        public Task UpdateReservationAsync(ReservationDTO reservationDTO);
    }
}
