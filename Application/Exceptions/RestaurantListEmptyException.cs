namespace Application.Exceptions
{
    public class RestaurantListEmptyException : Exception
    {
        public RestaurantListEmptyException()
        {
            
        }
        public RestaurantListEmptyException(string message)
            :base(message)
        {
            
        }
        public RestaurantListEmptyException(string message, Exception exception)
            :base (message, exception)
        {
            
        }
    }
}
