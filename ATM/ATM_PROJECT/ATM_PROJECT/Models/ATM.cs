
using ATM.Models;
using System.Text.Json;

namespace ATM
{
    internal class ATM
    {
        private readonly string filePath = "users.json";

        private List<User> users = new List<User>();

        public async Task LoadUsersAsync()
        {
            if (!File.Exists(filePath))
            {
                users = new List<User>();
                return;
            }

            string json = await File.ReadAllTextAsync(filePath);

            users = JsonSerializer.Deserialize<List<User>>(json)
                    ?? new List<User>();
        }

        private async Task SaveUsersAsync()
        {
            string json = JsonSerializer.Serialize(
                users,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            await File.WriteAllTextAsync(filePath, json);
        }

        public async Task<User> RegisterAsync()
        {
            User user = new User();

            user.GenerateUser();

            user.Id = users.Count == 0
                ? 1
                : users.Max(u => u.Id) + 1;

            user.Pin = Random.Shared.Next(1000, 10000).ToString();

            user.Balance = 1000;

            users.Add(user);

            await SaveUsersAsync();

            return user;
        }

        public User? Login(string cardNumber, string pin)
        {
            return users.FirstOrDefault(
                u => u.CardNumber == cardNumber && u.Pin == pin);
        }

        public async Task DepositAsync(User user, decimal amount)
        {
            user.AddMoney(amount);

            await SaveUsersAsync();
        }

        public async Task WithdrawAsync(User user, decimal amount)
        {
            decimal previousBalance = user.Balance;

            user.Withdraw(amount);

            if (user.Balance != previousBalance)
            {
                await SaveUsersAsync();
            }
        }

        public List<User> GetUsers()
        {
            return users;
        }
    }
}
