using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Automation.EbayTests.Helpers
{
    public static class NumbersHelper
    {
        public static decimal ExtractNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Price text is empty");

            // Remove everything except digits, dots and commas
            var cleaned = Regex.Replace(value, @"[^\d.,]", "");

            // Handle thousands separators (1,234.56 → 1234.56)
            if (cleaned.Contains(",") && cleaned.Contains("."))
                cleaned = cleaned.Replace(",", "");
            else
                cleaned = cleaned.Replace(",", ".");

            if (!decimal.TryParse(
                    cleaned,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out var result))
            {
                throw new FormatException($"Unable to parse price from '{value}'");
            }

            return result;
        }
    }
}
