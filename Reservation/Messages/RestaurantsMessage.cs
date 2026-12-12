using Reservation.Models;

namespace Reservation.Messages
{
    public class RestaurantsMessage(ICollection<RestaurantInfo> value) 
        : ValueChangedMessage<ICollection<RestaurantInfo>>(value)
    {

    }
}
