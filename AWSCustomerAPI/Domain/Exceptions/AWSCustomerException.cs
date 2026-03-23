namespace AWSCustomerAPI.Domain.Exceptions
{
    public abstract class CustomerException : Exception
    {
        protected CustomerException(string message) : base(message) { }
        protected CustomerException(string message, Exception inner) : base(message, inner) { }
    }
}
