namespace OrderLineItemsApi.Application.Shared
{
    public interface ISadcCurrencyValidator
    {
        bool IsValidPair(string countryCode, string currencyCode);
        IReadOnlyDictionary<string, HashSet<string>> GetAllowedPairs();
    }

    public class SadcCurrencyValidator : ISadcCurrencyValidator
    {
        private static readonly Dictionary<string, HashSet<string>> Allowed = new(StringComparer.OrdinalIgnoreCase)
        {
            ["AO"] = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "AOA" },
            ["BW"] = new HashSet<string> { "BWP" },
            ["KM"] = new HashSet<string> { "KMF" },
            ["CD"] = new HashSet<string> { "CDF" },
            ["SZ"] = new HashSet<string> { "SZL" },
            ["LS"] = new HashSet<string> { "LSL" },
            ["MG"] = new HashSet<string> { "MGA" },
            ["MW"] = new HashSet<string> { "MWK" },
            ["MU"] = new HashSet<string> { "MUR" },
            ["MZ"] = new HashSet<string> { "MZN" },
            ["NA"] = new HashSet<string> { "NAD" },
            ["SC"] = new HashSet<string> { "SCR" },
            ["ZA"] = new HashSet<string> { "ZAR" },
            ["TZ"] = new HashSet<string> { "TZS" },
            ["ZM"] = new HashSet<string> { "ZMW" },
            ["ZW"] = new HashSet<string> { "ZWL", "USD" },
        };

        public bool IsValidPair(string countryCode, string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(countryCode) || string.IsNullOrWhiteSpace(currencyCode)) return false;
            return Allowed.TryGetValue(countryCode.Trim().ToUpperInvariant(), out var set)
                   && set.Contains(currencyCode.Trim().ToUpperInvariant());
        }

        public IReadOnlyDictionary<string, HashSet<string>> GetAllowedPairs() => Allowed;
    }
}