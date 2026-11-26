
namespace ATM.Extensions
{
    public static class DecimalExtensions
    {
        public static string ToMoney(this decimal amount)
        {
            return $"{amount:F2}$";
        }
    }
}
