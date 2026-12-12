namespace Application.Exceptions
{
    public class RestaurantImageNotFoundException : Exception
    {
        public RestaurantImageNotFoundException()
        {

        }
        public RestaurantImageNotFoundException(string message)
            : base(message)
        {

        }
        public RestaurantImageNotFoundException(string message, Exception inner)
            : base(message, inner)
        {

        }
    }
}
