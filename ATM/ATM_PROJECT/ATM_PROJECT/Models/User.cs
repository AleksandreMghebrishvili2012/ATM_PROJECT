
namespace ATM.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string Pin { get; set; } = string.Empty;
        public decimal Balance { get; set; }

        public User()
        {
        }

        public User(int id, string firstname, string lastname,
            string cardnumber, string pin, decimal balance)
        {
            Id = id;
            FirstName = firstname;
            LastName = lastname;
            CardNumber = cardnumber;
            Pin = pin;
            Balance = balance;
        }

        public void AddMoney(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount!");
                return;
            }

            Balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount!");
                return;
            }

            if (amount > Balance)
            {
                Console.WriteLine("Insufficient balance!");
                return;
            }

            Balance -= amount;
        }

        private static readonly Random random = new Random();

        public void GenerateUser()
        {
            Console.Write("Enter your first name: ");
            FirstName = FormatName(Console.ReadLine() ?? "");

            Console.Write("Enter your last name: ");
            LastName = FormatName(Console.ReadLine() ?? "");

            CardNumber = "";

            for (int i = 0; i < 16; i++)
            {
                CardNumber += random.Next(0, 10).ToString();
            }
        }

        private static string FormatName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "";

            name = name.Trim().ToLower();

            return char.ToUpper(name[0]) + name.Substring(1);
        }

        public string GetFormattedCardNumber()
        {
            return string.Join("-",
                Enumerable.Range(0, 4)
                .Select(i => CardNumber.Substring(i * 4, 4)));
        }
    }
}
