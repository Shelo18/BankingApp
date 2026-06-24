namespace BankingApp.Models
{
    public enum TransactionType
    {
        BalanceInquiry,
        GetAmount,
        FillAmount,
        ChangePin,
        CurrencyConversion
    }

    public class Transaction
    {
        public DateTime TransactionDate { get; set; }
        public TransactionType TransactionType { get; set; }
        public decimal AmountGEL { get; set; }
        public decimal AmountUSD { get; set; }
        public decimal AmountEUR { get; set; }

        public override string ToString()
        {
            return $"{TransactionDate:yyyy-MM-dd HH:mm:ss}  {TransactionType,-18} " +
                   $" GEL: {AmountGEL,8:N2}  USD: {AmountUSD,8:N2}  EUR: {AmountEUR,8:N2}";
        }
    }
}
