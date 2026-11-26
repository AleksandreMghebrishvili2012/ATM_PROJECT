
using ATM.Database;
using ATM.Enums;
using ATM.Exceptions;
using ATM.Extensions;
using ATM.Interfaces;
using ATM.Models;
using ATM.Services;
using Spectre.Console;

namespace ATM
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            ATMDatabase database = new ATMDatabase();

            IUserService userService = new UserService(database);
            IATMService atmService = new ATMService(database);

            bool running = true;

            while (running)
            {
                Console.WriteLine("");
                var panel = new Panel("««««« ATM »»»»»");
                AnsiConsole.Write(panel);
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");
                Console.Write("\nChoose option: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("\nInvalid input!");
                    continue;
                }

                switch ((MenuOption)choice)
                {
                    case MenuOption.Register:
                        await RegisterAsync(userService);
                        break;

                    case MenuOption.Login:
                        User? user = await LoginAsync(userService);

                        if (user != null)
                            await ATMMenuAsync(user, atmService);

                        break;

                    case MenuOption.Exit:
                        running = false;
                        Console.WriteLine("\nGoodbye!");
                        break;

                    default:
                        Console.WriteLine("\nInvalid option!");
                        break;
                }
            }
        }

        static async Task RegisterAsync(IUserService userService)
        {
            try
            {
                User user = await userService.RegisterAsync();
                Console.WriteLine("");
                var panel = new Panel($"«««««««««« Welcome, {user.FirstName} »»»»»»»»»»");
                AnsiConsole.Write(panel);
                Console.WriteLine($"ID: {user.Id}");
                Console.WriteLine($"Name: « {user.FirstName} {user.LastName} »");
                Console.WriteLine($"Card number: {user.GetFormattedCardNumber()}");
                Console.WriteLine($"PIN: {user.Pin}");
                Console.WriteLine($"Balance: {user.Balance.ToMoney()}");
                Console.WriteLine("\nKeep your card number and PIN safe.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }
        }

        static async Task<User?> LoginAsync(IUserService userService)
        {
            try
            {
                Console.Write("\nEnter card number: ");
                string cardNumber = Console.ReadLine() ?? "";

                // logini saxelis gareshe, marto pinis da cardis nomrit
                cardNumber = cardNumber.Replace("-", "");

                Console.Write("Enter PIN: ");
                string pin = Console.ReadLine() ?? "";

                User user = await userService.LoginAsync(cardNumber, pin);

                Console.WriteLine($"\nWelcome, {user.FirstName}!");

                return user;
            }
            catch (UserNotFoundException ex)
            {
                Console.WriteLine($"\n{ex.Message}");
            }
            catch (InvalidPinException ex)
            {
                Console.WriteLine($"\n{ex.Message}");
            }

            return null;
        }

        static async Task ATMMenuAsync(User user, IATMService atmService)
        {
            bool loggedIn = true;

            //loginis shemdeg shegidzliat balansis naxva (sawyisi 0), depositi, withdraw transaction history da bolos shegidzliat gamoxvidet

            while (loggedIn)
            {
                Console.WriteLine("");
                var panel = new Panel("««««« ATM Menu »»»»»");
                AnsiConsole.Write(panel);
                Console.WriteLine("1. Check balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Transaction history");
                Console.WriteLine("5. Logout");
                Console.Write("\nChoose option: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("\nInvalid input!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        decimal balance = await atmService.CheckBalanceAsync(user);
                        Console.WriteLine($"\nBalance: {balance.ToMoney()}");
                        break;

                    case 2:
                        await DepositAsync(user, atmService);
                        break;

                    case 3:
                        await WithdrawAsync(user, atmService);
                        break;

                    case 4:
                        await ShowHistoryAsync(user, atmService);
                        break;

                    case 5:
                        loggedIn = false;
                        Console.WriteLine("\nLogged out successfully!");
                        break;

                    default:
                        Console.WriteLine("\nInvalid option!");
                        break;
                }
            }
        }

        static async Task DepositAsync(User user, IATMService atmService)
        {
            try
            {
                Console.Write("\nEnter deposit amount: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
                    throw new InvalidAmountException();

                await atmService.DepositAsync(user, amount);

                Console.WriteLine("\nDeposit successful!");
                Console.WriteLine($"New balance: {user.Balance.ToMoney()}");
            }
            catch (InvalidAmountException ex)
            {
                Console.WriteLine($"\n{ex.Message}");
            }
            catch (UserNotFoundException ex)
            {
                Console.WriteLine($"\n{ex.Message}");
            }
        }

        static async Task WithdrawAsync(User user, IATMService atmService)
        {
            try
            {
                Console.Write("\nEnter withdrawal amount: ");

                if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
                    throw new InvalidAmountException();

                await atmService.WithdrawAsync(user, amount);

                Console.WriteLine("\nWithdrawal successful!");
                Console.WriteLine($"New balance: {user.Balance.ToMoney()}");
            }
            catch (InvalidAmountException ex)
            {
                Console.WriteLine($"\n{ex.Message}");
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine($"\n{ex.Message}");
            }
            catch (UserNotFoundException ex)
            {
                Console.WriteLine($"\n{ex.Message}");
            }
        }

        static async Task ShowHistoryAsync(User user, IATMService atmService)
        {
            List<Transaction> transactions = await atmService.GetTransactionHistoryAsync(user);

            Console.WriteLine();

            if (transactions.Count == 0)
            {
                Console.WriteLine("No transactions found.");
                return;
            }

            Console.WriteLine("Transaction History:\n");

            foreach (Transaction transaction in transactions)
            {
                Console.WriteLine();
                var panel = new Panel("««««« Transaction History »»»»»");
                AnsiConsole.Write(panel);
                Console.WriteLine($"ID: {transaction.Id}");
                Console.WriteLine($"Type: {transaction.Type}");
                Console.WriteLine($"Amount: {transaction.Amount.ToMoney()}");
                Console.WriteLine($"Date: {transaction.Date}");
                Console.WriteLine();
            }
        }
    }
}
