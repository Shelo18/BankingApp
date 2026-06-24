using BankingApp.Models;
using BankingApp.Data;
using BankingApp.Logging;

namespace BankingApp.Services
{
    public class BankService
    {
        private readonly Account _account;
        private readonly JsonDataStore _dataStore;
        private readonly FileLogger _logger = FileLogger.Instance;

        private const decimal GelToUsdRate = 2.70m;
        private const decimal GelToEurRate = 2.95m;

        public BankService(Account account, JsonDataStore dataStore)
        {
            _account = account;
            _dataStore = dataStore;
        }

        public string FirstName => _account.FirstName;
        public string LastName => _account.LastName;

        public (decimal gel, decimal usd, decimal eur) CheckBalance()
        {
            AddTransaction(TransactionType.BalanceInquiry, 0, 0, 0);
            return (_account.BalanceGEL, _account.BalanceUSD, _account.BalanceEUR);
        }

        public bool WithdrawAmount(decimal amount, out string message)
        {
            try
            {
                if (amount <= 0)
                {
                    message = "Amount must be a positive number.";
                    return false;
                }

                if (amount > _account.BalanceGEL)
                {
                    message = "Insufficient balance. The requested withdrawal cannot be completed.";
                    _logger.LogWarning($"Failed withdrawal attempt: requested {amount} GEL, available {_account.BalanceGEL} GEL.");
                    return false;
                }

                _account.BalanceGEL -= amount;
                AddTransaction(TransactionType.GetAmount, -amount, 0, 0);
                message = $"Successfully withdrew {amount:N2} GEL.";
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error while withdrawing money.", ex);
                message = "An unexpected error occurred during the operation.";
                return false;
            }
        }

        public bool DepositAmount(decimal amount, out string message)
        {
            try
            {
                if (amount <= 0)
                {
                    message = "Amount must be a positive number.";
                    return false;
                }

                _account.BalanceGEL += amount;
                AddTransaction(TransactionType.FillAmount, amount, 0, 0);
                message = $"Successfully deposited {amount:N2} GEL.";
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error while depositing money.", ex);
                message = "An unexpected error occurred during the operation.";
                return false;
            }
        }

        public bool ChangePin(string oldPin, string newPin, out string message)
        {
            try
            {
                if (!ValidationService.IsPinValid(oldPin, _account.PinCode))
                {
                    message = "Old PIN code is incorrect.";
                    return false;
                }

                if (string.IsNullOrWhiteSpace(newPin) || newPin.Length != 4 || !newPin.All(char.IsDigit))
                {
                    message = "New PIN code must consist of 4 digits.";
                    return false;
                }

                _account.PinCode = newPin;
                AddTransaction(TransactionType.ChangePin, 0, 0, 0);
                message = "PIN code changed successfully.";
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error while changing PIN.", ex);
                message = "An unexpected error occurred during the operation.";
                return false;
            }
        }

        public bool ConvertCurrency(string fromCurrency, string toCurrency, decimal amount, out string message)
        {
            try
            {
                fromCurrency = fromCurrency.ToUpperInvariant();
                toCurrency = toCurrency.ToUpperInvariant();

                if (amount <= 0)
                {
                    message = "Amount must be a positive number.";
                    return false;
                }

                decimal availableBalance = GetBalanceByCurrency(fromCurrency);

                if (amount > availableBalance)
                {
                    message = $"Insufficient balance in {fromCurrency}.";
                    return false;
                }

                decimal convertedAmount = ConvertBetweenCurrencies(amount, fromCurrency, toCurrency);

                AdjustBalance(fromCurrency, -amount);
                AdjustBalance(toCurrency, convertedAmount);

                AddTransaction(TransactionType.CurrencyConversion,
                    fromCurrency == "GEL" ? -amount : 0,
                    fromCurrency == "USD" ? -amount : (toCurrency == "USD" ? convertedAmount : 0),
                    fromCurrency == "EUR" ? -amount : (toCurrency == "EUR" ? convertedAmount : 0));

                message = $"Converted {amount:N2} {fromCurrency} -> {convertedAmount:N2} {toCurrency}.";
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error during currency conversion.", ex);
                message = "An unexpected error occurred during the operation.";
                return false;
            }
        }

        private decimal GetBalanceByCurrency(string currency) => currency switch
        {
            "GEL" => _account.BalanceGEL,
            "USD" => _account.BalanceUSD,
            "EUR" => _account.BalanceEUR,
            _ => throw new ArgumentException("Unknown currency.")
        };

        private void AdjustBalance(string currency, decimal amount)
        {
            switch (currency)
            {
                case "GEL": _account.BalanceGEL += amount; break;
                case "USD": _account.BalanceUSD += amount; break;
                case "EUR": _account.BalanceEUR += amount; break;
                default: throw new ArgumentException("Unknown currency.");
            }
        }

        private decimal ConvertBetweenCurrencies(decimal amount, string from, string to)
        {
            if (from == to) return amount;

            decimal amountInGel = from switch
            {
                "GEL" => amount,
                "USD" => amount * GelToUsdRate,
                "EUR" => amount * GelToEurRate,
                _ => throw new ArgumentException("Unknown currency.")
            };

            decimal result = to switch
            {
                "GEL" => amountInGel,
                "USD" => amountInGel / GelToUsdRate,
                "EUR" => amountInGel / GelToEurRate,
                _ => throw new ArgumentException("Unknown currency.")
            };

            return Math.Round(result, 2);
        }

        public List<Transaction> GetLastFiveTransactions()
        {
            return _account.TransactionHistory
                .OrderByDescending(t => t.TransactionDate)
                .Take(5)
                .ToList();
        }

        private void AddTransaction(TransactionType type, decimal gel, decimal usd, decimal eur)
        {
            var transaction = new Transaction
            {
                TransactionDate = DateTime.Now,
                TransactionType = type,
                AmountGEL = gel,
                AmountUSD = usd,
                AmountEUR = eur
            };

            _account.TransactionHistory.Add(transaction);
            SaveChanges();
        }

        public void SaveChanges()
        {
            _dataStore.SaveAccount(_account);
        }
    }
}
