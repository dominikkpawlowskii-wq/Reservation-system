namespace Application.Exceptions
{
    public class RestaurantTableNotFoundException : Exception
    {
        public RestaurantTableNotFoundException()
        {

        }
        public RestaurantTableNotFoundException(string message)
            : base(message)
        {

        }
        public RestaurantTableNotFoundException(string message, Exception inner)
            : base(message, inner)
        {

        }
    }
}
