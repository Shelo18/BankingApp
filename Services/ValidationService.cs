using System.Globalization;
using BankingApp.Models;

namespace BankingApp.Services
{
    public static class ValidationService
    {
        public static bool IsCardNumberValid(string inputCardNumber, string storedCardNumber)
        {
            if (string.IsNullOrWhiteSpace(inputCardNumber))
                return false;

            string cleanedInput = inputCardNumber.Trim();

            string digitsOnly = cleanedInput.Replace("-", "").Replace(" ", "");

            if (digitsOnly.Length != 16 || !digitsOnly.All(char.IsDigit))
                return false;

            string normalizedStored = storedCardNumber.Replace("-", "").Replace(" ", "");

            return digitsOnly == normalizedStored;
        }

        public static bool IsExpirationDateValid(string inputExpDate, string storedExpDate)
        {
            if (string.IsNullOrWhiteSpace(inputExpDate))
                return false;

            string cleaned = inputExpDate.Trim();

            if (!DateTime.TryParseExact(
                    cleaned,
                    "MM/yy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedDate))
            {
                return false;
            }

            if (cleaned != storedExpDate.Trim())
                return false;

            DateTime lastValidDay = new DateTime(parsedDate.Year, parsedDate.Month, 1)
                .AddMonths(1)
                .AddDays(-1);

            return lastValidDay >= DateTime.Today;
        }

        public static bool IsCvcValid(string inputCvc, string storedCvc)
        {
            if (string.IsNullOrWhiteSpace(inputCvc))
                return false;

            string cleaned = inputCvc.Trim();

            if (cleaned.Length != 3 || !cleaned.All(char.IsDigit))
                return false;

            return cleaned == storedCvc.Trim();
        }

        public static bool IsPinValid(string inputPin, string storedPin)
        {
            if (string.IsNullOrWhiteSpace(inputPin))
                return false;

            string cleaned = inputPin.Trim();

            if (cleaned.Length != 4 || !cleaned.All(char.IsDigit))
                return false;

            return cleaned == storedPin.Trim();
        }

        public static bool TryParseAmount(string input, out decimal amount)
        {
            return decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out amount)
                   && amount > 0;
        }
    }
}
