namespace Application.Exceptions
{
    public class AccountListEmptyException : Exception
    {
        public AccountListEmptyException()
        {
            
        }
        public AccountListEmptyException(string message)
            :base(message)
        {
            
        }
        public AccountListEmptyException(string message, Exception inner)
            :base(message, inner) 
        {
            
        }
    }
}
