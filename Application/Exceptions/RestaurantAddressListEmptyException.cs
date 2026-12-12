namespace Application.Exceptions
{
    public class RestaurantAddressListEmptyException : Exception
    {
        public RestaurantAddressListEmptyException()
        {
            
        }
        public RestaurantAddressListEmptyException(string message)
            :base(message)
        {
            
        }
        public RestaurantAddressListEmptyException(string message, Exception inner)
            : base(message, inner)
        {
            
        }
    }
}
