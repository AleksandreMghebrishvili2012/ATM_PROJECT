
using ATM.Models;
using System.Text.Json;

namespace ATM.Database
{
    public class ATMDatabase
    {
        private readonly string usersPath =
            Path.Combine(AppContext.BaseDirectory, "Data", "users.json");

        private readonly string transactionsPath =
            Path.Combine(AppContext.BaseDirectory, "Data", "transactions.json");

        private readonly SemaphoreSlim semaphore = new(1, 1);

        public async Task<List<User>> GetUsersAsync()
        {
            await semaphore.WaitAsync();

            try
            {
                if (!File.Exists(usersPath))
                    return new List<User>();

                string json = await File.ReadAllTextAsync(usersPath);

                return JsonSerializer.Deserialize<List<User>>(json)
                       ?? new List<User>();
            }
            finally
            {
                semaphore.Release();
            }
        }

        public async Task SaveUsersAsync(List<User> users)
        {
            await semaphore.WaitAsync();

            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(usersPath)!);

                string json = JsonSerializer.Serialize(
                    users,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                await File.WriteAllTextAsync(usersPath, json);
            }
            finally
            {
                semaphore.Release();
            }
        }

        public async Task<List<Transaction>> GetTransactionsAsync()
        {
            await semaphore.WaitAsync();

            try
            {
                if (!File.Exists(transactionsPath))
                    return new List<Transaction>();

                string json =
                    await File.ReadAllTextAsync(transactionsPath);

                return JsonSerializer.Deserialize<List<Transaction>>(json)
                       ?? new List<Transaction>();
            }
            finally
            {
                semaphore.Release();
            }
        }

        public async Task SaveTransactionsAsync(
            List<Transaction> transactions)
        {
            await semaphore.WaitAsync();

            try
            {
                Directory.CreateDirectory(
                    Path.GetDirectoryName(transactionsPath)!);

                string json = JsonSerializer.Serialize(
                    transactions,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                await File.WriteAllTextAsync(
                    transactionsPath, json);
            }
            finally
            {
                semaphore.Release();
            }
        }
    }
}
