
using ATM.Database;
using ATM.Enums;
using ATM.Exceptions;
using ATM.Interfaces;
using ATM.Models;

namespace ATM.Services
{
    public class ATMService : IATMService
    {
        private readonly ATMDatabase database;

        public ATMService(ATMDatabase database)
        {
            this.database = database;
        }

        public Task<decimal> CheckBalanceAsync(User user)
        {
            return Task.FromResult(user.Balance);
        }

        public async Task DepositAsync(User user, decimal amount)
        {
            if (amount <= 0)
                throw new InvalidAmountException();

            List<User> users = await database.GetUsersAsync();

            User? existingUser = users.FirstOrDefault(
                u => u.Id == user.Id);

            if (existingUser == null)
                throw new UserNotFoundException();

            user.Balance += amount;
            existingUser.Balance = user.Balance;

            await database.SaveUsersAsync(users);

            await AddTransactionAsync(
                user.Id, TransactionType.Deposit, amount);
        }

        public async Task WithdrawAsync(User user, decimal amount)
        {
            if (amount <= 0)
                throw new InvalidAmountException();

            if (amount > user.Balance)
                throw new InsufficientBalanceException();

            List<User> users = await database.GetUsersAsync();

            User? existingUser = users.FirstOrDefault(
                u => u.Id == user.Id);

            if (existingUser == null)
                throw new UserNotFoundException();

            user.Balance -= amount;
            existingUser.Balance = user.Balance;

            await database.SaveUsersAsync(users);

            await AddTransactionAsync(
                user.Id, TransactionType.Withdraw, amount);
        }

        private async Task AddTransactionAsync(
            int userId,
            TransactionType type,
            decimal amount)
        {
            List<Transaction> transactions =
                await database.GetTransactionsAsync();

            int id = transactions.Count == 0
                ? 1
                : transactions.Max(t => t.Id) + 1;

            Transaction transaction = new Transaction(
                id, userId, type, amount);

            transactions.Add(transaction);

            await database.SaveTransactionsAsync(transactions);
        }

        public async Task<List<Transaction>> GetTransactionHistoryAsync(
            User user)
        {
            List<Transaction> transactions =
                await database.GetTransactionsAsync();

            return transactions
                .Where(t => t.UserId == user.Id)
                .OrderByDescending(t => t.Date)
                .ToList();
        }
    }
}
