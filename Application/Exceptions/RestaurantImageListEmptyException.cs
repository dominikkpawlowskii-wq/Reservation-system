namespace Application.Exceptions
{
    public class RestaurantImageListEmptyException : Exception
    {
        public RestaurantImageListEmptyException()
        {
            
        }
        public RestaurantImageListEmptyException(string message)
            :base(message)
        {
            
        }

        public RestaurantImageListEmptyException(string message, Exception inner)
            :base (message, inner)
        {
            
        }
    }
}
