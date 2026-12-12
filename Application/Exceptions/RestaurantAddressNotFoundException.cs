namespace Application.Exceptions
{
    public class RestaurantAddressNotFoundException : Exception
    {
        public RestaurantAddressNotFoundException()
        {

        }
        public RestaurantAddressNotFoundException(string message)
            : base(message)
        {

        }
        public RestaurantAddressNotFoundException(string message, Exception inner)
            : base(message, inner)
        {

        }
    }
}
