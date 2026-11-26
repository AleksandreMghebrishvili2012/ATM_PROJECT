
using ATM.Models;

namespace ATM.Interfaces
{
    public interface IUserService
    {
        Task<User> RegisterAsync();

        Task<User> LoginAsync(string cardNumber, string pin);
    }

    public interface IATMService
    {
        Task<decimal> CheckBalanceAsync(User user);

        Task DepositAsync(User user, decimal amount);

        Task WithdrawAsync(User user, decimal amount);

        Task<List<Transaction>> GetTransactionHistoryAsync(User user);
    }
}
