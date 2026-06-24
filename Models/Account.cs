namespace BankingApp.Models
{
    public class Account
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public Card CardDetails { get; set; } = new Card();
        public string PinCode { get; set; } = string.Empty;

        public decimal BalanceGEL { get; set; }
        public decimal BalanceUSD { get; set; }
        public decimal BalanceEUR { get; set; }

        public List<Transaction> TransactionHistory { get; set; } = new List<Transaction>();
    }
}
