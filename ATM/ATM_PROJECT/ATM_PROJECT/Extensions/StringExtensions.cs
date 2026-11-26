
namespace ATM.Extensions
{
    public static class StringExtensions
    {
        public static bool IsValidPin(this string pin)
        {
            return pin.Length == 4 &&
                   pin.All(char.IsDigit);
        }

        public static bool IsValidCardNumber(this string cardNumber)
        {
            return cardNumber.Length == 16 &&
                   cardNumber.All(char.IsDigit);
        }
    }
}
