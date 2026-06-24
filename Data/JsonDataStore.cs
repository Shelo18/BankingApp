using System.Text.Json;
using System.Text.Json.Serialization;
using BankingApp.Models;
using BankingApp.Logging;

namespace BankingApp.Data
{
    public class JsonDataStore
    {
        private readonly string _filePath;
        private readonly FileLogger _logger = FileLogger.Instance;

        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public JsonDataStore(string fileName = "data.json")
        {
            _filePath = Path.Combine(FindProjectRoot(), fileName);
        }

        private static string FindProjectRoot()
        {
            string currentDirectory = AppContext.BaseDirectory;
            DirectoryInfo? directory = new DirectoryInfo(currentDirectory);

            while (directory != null)
            {
                bool hasCsproj = directory.GetFiles("*.csproj").Length > 0;
                if (hasCsproj)
                {
                    return directory.FullName;
                }

                directory = directory.Parent;
            }

            return AppContext.BaseDirectory;
        }
        private Account CreateDefaultAccount()
        {
            return new Account
            {
                FirstName = "Nikolozi",
                LastName = "Shelia",
                CardDetails = new Card
                {
                    CardNumber = "1234-5678-9012-3456",
                    ExpirationDate = "12/28",
                    CVC = "123"
                },
                PinCode = "1234",
                BalanceGEL = 100,
                BalanceUSD = 0,
                BalanceEUR = 0,
                TransactionHistory = new List<Transaction>()
            };
        }

        public Account LoadAccount()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    _logger.LogWarning("data.json file was not found. Creating a new default account.");
                    var defaultAccount = CreateDefaultAccount();
                    SaveAccount(defaultAccount);
                    return defaultAccount;
                }

                string json = File.ReadAllText(_filePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    _logger.LogWarning("data.json file is empty. Creating a new default account.");
                    var defaultAccount = CreateDefaultAccount();
                    SaveAccount(defaultAccount);
                    return defaultAccount;
                }

                var account = JsonSerializer.Deserialize<Account>(json, _options);

                if (account == null)
                {
                    _logger.LogWarning("Failed to read data.json file. Creating a new account.");
                    var defaultAccount = CreateDefaultAccount();
                    SaveAccount(defaultAccount);
                    return defaultAccount;
                }

                _logger.LogInfo("Account data loaded successfully.");
                return account;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while loading account data.", ex);
                return CreateDefaultAccount();
            }
        }

        public void SaveAccount(Account account)
        {
            try
            {
                string json = JsonSerializer.Serialize(account, _options);
                File.WriteAllText(_filePath, json);
                _logger.LogInfo("Account data saved successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while saving account data.", ex);
            }
        }
    }
}
