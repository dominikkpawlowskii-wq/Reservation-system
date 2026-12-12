namespace Application.Exceptions
{
    public class ReservationListEmptyException : Exception
    {
        public ReservationListEmptyException()
        {
            
        }
        public ReservationListEmptyException(string message)
            :base(message) 
        {
            
        }
        public ReservationListEmptyException(string message, Exception inner)
            :base (message, inner)
        {
            
        }
    }
}
