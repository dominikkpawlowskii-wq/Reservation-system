namespace Reservation.Messages
{
    public class ReservationMessage((string, ReservationDTO) value)
        : ValueChangedMessage<(string, ReservationDTO)>(value)
    {

    }
}
