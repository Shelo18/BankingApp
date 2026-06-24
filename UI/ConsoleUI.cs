using BankingApp.Models;
using BankingApp.Services;
using BankingApp.Data;
using BankingApp.Logging;

namespace BankingApp.UI
{
    public class ConsoleUI
    {
        private readonly FileLogger _logger = FileLogger.Instance;
        private const int MaxAttempts = 3;

        public void Run()
        {
            var dataStore = new JsonDataStore("data.json");
            var account = dataStore.LoadAccount();
            var bankService = new BankService(account, dataStore);


            bool cardValidated = ValidateCardWithRetries(account);
            if (!cardValidated)
            {
                Console.WriteLine();
                Console.WriteLine("You entered invalid card details too many times. Please leave the application.");
                _logger.LogWarning("User was logged out: card validation failed.");
                return;
            }

            bool pinValidated = ValidatePinWithRetries(account);
            if (!pinValidated)
            {
                Console.WriteLine();
                Console.WriteLine("You entered the wrong PIN too many times. Please leave the application.");
                _logger.LogWarning("User was logged out: PIN validation failed.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Hello, {account.FirstName} {account.LastName}!");
            _logger.LogInfo($"User {account.FirstName} {account.LastName} successfully logged in.");

            RunMainMenuLoop(bankService);
        }
        private bool ValidateCardWithRetries(Account account)
        {
            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                Console.WriteLine($" Enter card details (attempt {attempt}/{MaxAttempts})");

                Console.Write("Enter card number (format: 1234-5678-9012-3456): ");
                string cardNumber = Console.ReadLine() ?? string.Empty;

                Console.Write("Enter expiration date (format: MM/yy): ");
                string expDate = Console.ReadLine() ?? string.Empty;

                Console.Write("Enter CVC code: ");
                string cvc = Console.ReadLine() ?? string.Empty;

                bool isCardNumberOk = ValidationService.IsCardNumberValid(cardNumber, account.CardDetails.CardNumber);
                bool isExpDateOk = ValidationService.IsExpirationDateValid(expDate, account.CardDetails.ExpirationDate);
                bool isCvcOk = ValidationService.IsCvcValid(cvc, account.CardDetails.CVC);

                if (isCardNumberOk && isExpDateOk && isCvcOk)
                {
                    Console.WriteLine("Card details confirmed.");
                    Console.WriteLine();
                    return true;
                }

                Console.WriteLine("Invalid data. Please check the card number, expiration date and CVC.");
                Console.WriteLine();
                _logger.LogWarning($"Failed card validation attempt #{attempt}.");
            }

            return false;
        }

        private bool ValidatePinWithRetries(Account account)
        {
            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                Console.Write($"Enter PIN code (attempt {attempt}/{MaxAttempts}): ");
                string pin = Console.ReadLine() ?? string.Empty;

                if (ValidationService.IsPinValid(pin, account.PinCode))
                {
                    return true;
                }

                Console.WriteLine("Invalid PIN code. Please try again.");
                _logger.LogWarning($"Failed PIN validation attempt #{attempt}.");
            }

            return false;
        }

        private void RunMainMenuLoop(BankService bankService)
        {
            bool exit = false;

            while (!exit)
            {
                PrintMenu();
                string choice = Console.ReadLine() ?? string.Empty;

                try
                {
                    switch (choice.Trim())
                    {
                        case "1":
                            HandleCheckBalance(bankService);
                            break;
                        case "2":
                            HandleWithdraw(bankService);
                            break;
                        case "3":
                            HandleLastFiveTransactions(bankService);
                            break;
                        case "4":
                            HandleDeposit(bankService);
                            break;
                        case "5":
                            HandleChangePin(bankService);
                            break;
                        case "6":
                            HandleCurrencyConversion(bankService);
                            break;
                        case "0":
                            exit = true;
                            Console.WriteLine("Thank you for using our service. Goodbye!");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please select one of the menu options.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error while processing a menu operation.", ex);
                    Console.WriteLine("An error occurred while processing the operation. Please try again.");
                }

                if (!exit)
                {
                    Console.WriteLine();
                    Console.WriteLine("Press Enter to return to the main menu...");
                    Console.ReadLine();
                    Console.Clear();
                }
            }
        }

        private void PrintMenu()
        {
            Console.WriteLine("MAIN MENU");
            Console.WriteLine("1. Check balance");
            Console.WriteLine("2. Withdraw money from account");
            Console.WriteLine("3. Last 5 transactions");
            Console.WriteLine("4. Deposit money to account");
            Console.WriteLine("5. Change PIN code");
            Console.WriteLine("6. Currency conversion");
            Console.WriteLine("0. Exit");
            Console.WriteLine();
            Console.Write("Choose an action: ");
        }

        private void HandleCheckBalance(BankService bankService)
        {
            var (gel, usd, eur) = bankService.CheckBalance();
            Console.WriteLine();
            Console.WriteLine("Current balance");
            Console.WriteLine($"GEL: {gel:N2}");
            Console.WriteLine($"USD: {usd:N2}");
            Console.WriteLine($"EUR: {eur:N2}");
        }

        private void HandleWithdraw(BankService bankService)
        {
            Console.Write("Enter amount to withdraw (GEL): ");
            string input = Console.ReadLine() ?? string.Empty;

            if (!ValidationService.TryParseAmount(input, out decimal amount))
            {
                Console.WriteLine("Invalid amount format. Please enter a positive number.");
                return;
            }

            bool success = bankService.WithdrawAmount(amount, out string message);
            Console.WriteLine(message);
        }

        private void HandleDeposit(BankService bankService)
        {
            Console.Write("Enter amount to deposit (GEL): ");
            string input = Console.ReadLine() ?? string.Empty;

            if (!ValidationService.TryParseAmount(input, out decimal amount))
            {
                Console.WriteLine("Invalid amount format. Please enter a positive number.");
                return;
            }

            bool success = bankService.DepositAmount(amount, out string message);
            Console.WriteLine(message);
        }

        private void HandleLastFiveTransactions(BankService bankService)
        {
            var transactions = bankService.GetLastFiveTransactions();

            Console.WriteLine();
            Console.WriteLine("Last 5 transactions:");

            if (transactions.Count == 0)
            {
                Console.WriteLine("Transaction history is empty.");
                return;
            }

            foreach (var transaction in transactions)
            {
                Console.WriteLine(transaction.ToString());
            }
        }

        private void HandleChangePin(BankService bankService)
        {
            Console.Write("Enter old PIN code: ");
            string oldPin = Console.ReadLine() ?? string.Empty;

            Console.Write("Enter new PIN code (4 digits): ");
            string newPin = Console.ReadLine() ?? string.Empty;

            bool success = bankService.ChangePin(oldPin, newPin, out string message);
            Console.WriteLine(message);
        }

        private void HandleCurrencyConversion(BankService bankService)
        {
            Console.WriteLine("Available currencies: GEL, USD, EUR");

            Console.Write("Convert from currency: ");
            string fromCurrency = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

            Console.Write("Convert to currency: ");
            string toCurrency = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();

            if (!IsSupportedCurrency(fromCurrency) || !IsSupportedCurrency(toCurrency))
            {
                Console.WriteLine("Supported currencies are only: GEL, USD, EUR.");
                return;
            }

            Console.Write("Enter amount to convert: ");
            string input = Console.ReadLine() ?? string.Empty;

            if (!ValidationService.TryParseAmount(input, out decimal amount))
            {
                Console.WriteLine("Invalid amount format. Please enter a positive number.");
                return;
            }

            bool success = bankService.ConvertCurrency(fromCurrency, toCurrency, amount, out string message);
            Console.WriteLine(message);
        }

        private bool IsSupportedCurrency(string currency)
        {
            return currency == "GEL" || currency == "USD" || currency == "EUR";
        }
    }
}
