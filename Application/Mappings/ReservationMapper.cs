namespace Application.Mappings
{
    public class ReservationMapper : IReservationMapper
    {
        public Reservation MapToModel(ReservationDTO reservationDTO)
        {
            return new Reservation
            {
                AccountId = reservationDTO.AccountId,
                DateReservation = reservationDTO.DateReservation,
                HourEndReservation = reservationDTO.HourEndReservation,
                HourStartReservation = reservationDTO.HourStartReservation,
                Price = reservationDTO.Price,
                RestaurantTableId = reservationDTO.RestaurantTableId,
            };
        }

        public ReservationDTO MapToDTO(Reservation reservation)
        {
            return new ReservationDTO(reservation.AccountId, reservation.RestaurantTableId, reservation.DateReservation ?? "", reservation.HourStartReservation ?? "", reservation.HourEndReservation ?? "", reservation.Price);
        }

        public ReservationForAccountDTO MapToResDTO(Reservation reservation)
        {
            return new ReservationForAccountDTO(reservation.AccountId, reservation.RestaurantTableId, reservation.DateReservation ?? "", reservation.HourStartReservation ?? "", reservation.HourEndReservation ?? "", reservation.Price, reservation.RestaurantTable ?? new RestaurantTable());
        }

        public IEnumerable<ReservationForAccountDTO> MapToDTO(IEnumerable<Reservation> reservations)
        {
            ICollection<ReservationForAccountDTO> reservationsDTO = [];

            foreach (var reservation in reservations)
            {
                ReservationForAccountDTO reservationForAccountDTO = MapToResDTO(reservation);
                reservationsDTO.Add(reservationForAccountDTO);
            }
            return reservationsDTO;
        }

        public IEnumerable<ReservationDTO> MapToResDTO(IEnumerable<Reservation> reservations)
        {
            ICollection<ReservationDTO> reservationDTO = [];

            foreach (var reservation in reservations)
            {
                reservationDTO.Add(MapToDTO(reservation));
            }
            return reservationDTO;
        }
    }
}
