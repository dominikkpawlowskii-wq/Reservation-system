namespace Application.Interfaces
{
    public interface IReservationMapper
    {
        public ReservationDTO MapToDTO(Reservation reservation);
        public Reservation MapToModel(ReservationDTO reservationDTO);
        public ReservationForAccountDTO MapToResDTO(Reservation reservation);
        public IEnumerable<ReservationForAccountDTO> MapToDTO(IEnumerable<Reservation> reservations);
        public IEnumerable<ReservationDTO> MapToResDTO(IEnumerable<Reservation> reservations);
    }
}
