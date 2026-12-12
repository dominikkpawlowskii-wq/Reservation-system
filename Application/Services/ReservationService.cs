namespace Application.Services
{
    public class ReservationService(IReservationRepository reservationRepository, IAccountRepository accountRepository
        , IReservationMapper reservationMapper) : IReservationService
    {
        public async Task<ReservationDTO> GetReservationAsync(ReservationDTO reservationDTO)
        {
            var reservation = reservationMapper.MapToModel(reservationDTO);

            reservation = await reservationRepository.GetAsync(reservation);
            return reservationMapper.MapToDTO(reservation);
        }

        public async Task<ReservationDTO> AddReservationAsync(ReservationDTO reservationDTO)
        {
            var reservation = reservationMapper.MapToModel(reservationDTO);

            if (reservationDTO?.DateReservation?.Length < 2 &&
                reservationDTO?.HourStartReservation?.Length < 2 &&
                reservationDTO?.HourEndReservation?.Length < 2)
            {
                throw new ArgumentException("Reservation incorrect!");
            }
            return reservationMapper.MapToDTO(await reservationRepository.CreateAsync(reservation!));
        }

        public async Task<IEnumerable<ReservationDTO>> GetAllReservationsAsync()
        {
            var reservations = await reservationRepository.GetAllAsync();
            if (!reservations.Any())
                throw new ReservationListEmptyException("Reservations Empty!");
            return reservationMapper.MapToResDTO(reservations);
        }

        public async Task<IEnumerable<ReservationForAccountDTO>> GetReservationsForAccountAsync(int id)
        {
            var account = await accountRepository.GetByIdAsync(id) ?? throw new AccountNotFoundException("Account doesnt exist!");

            var result = await reservationRepository.GetAllByIdAsync(account!.Id);
            return reservationMapper.MapToDTO(result);
        }

        public async Task UpdateReservationAsync(ReservationDTO reservationDTO)
        {
            var reservation = reservationMapper.MapToModel(reservationDTO);

            reservation = await reservationRepository.GetAsync(reservation) ?? throw new ReservationNotFoundException("Reservation doesnt exist!");

            await reservationRepository.UpdateAsync(reservation);
        }

        public async Task<ReservationDTO> GetReservationAsync(string date, int tableId)
        {
            var reservation = await reservationRepository.GetAsync(date, tableId);
            return reservationMapper.MapToDTO(reservation);
        }

        public async Task DeleteReservationAsync(string date, int idTable)
        {
            var reservation = await reservationRepository.GetAsync(date, idTable) ?? throw new ReservationNotFoundException("Reservation doesnt exist!");

            await reservationRepository.DeleteAsync(reservation);
        }
    }
}
