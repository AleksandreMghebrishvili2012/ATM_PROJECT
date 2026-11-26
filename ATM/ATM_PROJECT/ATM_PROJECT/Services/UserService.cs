
using ATM.Database;
using ATM.Exceptions;
using ATM.Extensions;
using ATM.Interfaces;
using ATM.Models;

namespace ATM.Services
{
    public class UserService : IUserService
    {
        private readonly ATMDatabase database;

        public UserService(ATMDatabase database)
        {
            this.database = database;
        }

        public async Task<User> RegisterAsync()
        {
            List<User> users = await database.GetUsersAsync();

            User user = new User();

            do
            {
                user.GenerateUser();
            }
            while (users.Any(u => u.CardNumber == user.CardNumber));

            user.Id = users.Count == 0
                ? 1
                : users.Max(u => u.Id) + 1;

            user.Pin = Random.Shared.Next(1000, 10000).ToString();
            user.Balance = 0;

            users.Add(user);

            await database.SaveUsersAsync(users);

            return user;
        }

        public async Task<User> LoginAsync(
            string cardNumber,
            string pin)
        {
            if (!cardNumber.IsValidCardNumber())
                throw new UserNotFoundException("Invalid card number!");

            if (!pin.IsValidPin())
                throw new InvalidPinException();

            List<User> users = await database.GetUsersAsync();

            User? user = users.FirstOrDefault(
                u => u.CardNumber == cardNumber);

            if (user == null)
                throw new UserNotFoundException();

            if (user.Pin != pin)
                throw new InvalidPinException();

            return user;
        }
    }
}
