namespace Application.Exceptions
{
    public class RestaurantTableListEmptyException : Exception
    {
        public RestaurantTableListEmptyException()
        {
            
        }
        public RestaurantTableListEmptyException(string message)
            :base(message)
        {
            
        }
        public RestaurantTableListEmptyException(string message, Exception inner)
            :base (message, inner)
        {
            
        }
    }
}
