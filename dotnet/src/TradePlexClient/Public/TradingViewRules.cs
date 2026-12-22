using System.Security.Cryptography;
using System.Text;

namespace TradePlex;

public static class TradingViewRules
{
    public const int MaxBodyBytes = 4096, PerMinute = 60;
    public const int MaxSources = 20;
    public static readonly string[] SenderAddresses = ["52.89.214.238", "34.212.75.30", "54.218.53.128", "52.32.178.7"];
    public static string LegacyUnits(string units) => units is "Pips" or "Price" or "Percent" ? units
        : throw new InvalidOperationException("Choose Pips, Price or Percent for legacy PineConnector SL and TP.");
    public static decimal StopPrice(decimal value, string units, decimal entry, decimal? point, bool buy, bool sl)
    {
        if (units == "Price") return value;
        if (entry <= 0 || units == "Pips" && point is not > 0) throw new InvalidOperationException("The broker entry price and quoting point are needed for these SL and TP units.");
        var distance = units == "Pips" ? value * 10m * point!.Value : entry * value / 100m;
        var price = entry + (buy == sl ? -distance : distance);
        return price > 0 ? price : throw new InvalidOperationException("The SL or TP distance would give a price at or below zero.");
    }
    public static string PriceDistances(decimal entry, decimal? sl, IEnumerable<decimal> tps)
    {
        string Number(decimal value) => value.ToString("0.########", System.Globalization.CultureInfo.InvariantCulture);
        var parts = new List<string>();
        if (sl is { } stop) parts.Add("SL " + Number(Math.Abs(entry - stop)));
        parts.AddRange(tps.Select((tp, index) => "TP" + (index + 1) + " " + Number(Math.Abs(tp - entry))));
        return parts.Count == 0 ? "" : " Alert price distances from the entry: " + string.Join(", ", parts) + ".";
    }
    public const string Source = "TradingView";
    public static string NewKey()
    {
        using var rng = RandomNumberGenerator.Create();
        var bytes = new byte[32]; rng.GetBytes(bytes);
        return "tvs_" + Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
    public static string Hash(string value)
    {
        using var sha = SHA256.Create();
        return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", "").ToLowerInvariant();
    }
    private static bool AlphaNumeric(char c) => c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9';
    public static bool KeyShape(string key) => key.Length == 47 && key.StartsWith("tvs_", StringComparison.Ordinal) && key.Substring(4).All(c => AlphaNumeric(c) || c is '-' or '_');
    public static bool TradingViewIp(string ip) => ip is "52.89.214.238" or "34.212.75.30" or "54.218.53.128" or "52.32.178.7";
    public static bool OwnTrade(string routeId, string orderRouteId, long account, long orderAccount, string symbol, string orderSymbol) =>
        routeId.Length > 0 && routeId == orderRouteId && account == orderAccount && symbol.Equals(orderSymbol, StringComparison.OrdinalIgnoreCase);
    public static bool TooOld(DateTime sent, DateTime now, int maxAgeSeconds) => sent < now.AddSeconds(-Math.Max(1, Math.Min(86400, maxAgeSeconds)));
}
