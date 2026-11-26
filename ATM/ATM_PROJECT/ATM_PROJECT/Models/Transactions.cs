
using ATM.Enums;

namespace ATM.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        public Transaction()
        {
        }

        public Transaction(
            int id,
            int userId,
            TransactionType type,
            decimal amount)
        {
            Id = id;
            UserId = userId;
            Type = type;
            Amount = amount;
            Date = DateTime.Now;
        }
    }
}
