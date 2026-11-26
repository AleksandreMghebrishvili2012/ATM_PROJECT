
namespace ATM.Exceptions
{
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException(string message = "User was not found.")
            : base(message)
        {
        }
    }

    public class InvalidPinException : Exception
    {
        public InvalidPinException(string message = "Incorrect PIN!")
            : base(message)
        {
        }
    }

    public class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message = "Insufficient balance!")
            : base(message)
        {
        }
    }

    public class InvalidAmountException : Exception
    {
        public InvalidAmountException(string message = "Amount must be greater than zero!")
            : base(message)
        {
        }
    }
}
