using System.Globalization;

namespace FC.Com.Services;

/// <summary>The two limits on an individual TradingView bot; Telegram routes do not use them.</summary>
public static class TradingViewBotLimits
{
    public const int StartingTradesPerHour = 20;
    public static decimal StartingLot(decimal? botLot, decimal? normalLot)
    {
        var basis = botLot is > 0 ? botLot.Value : normalLot is > 0 ? normalLot.Value : .1m;
        return Math.Max(.01m, decimal.Round(basis * 10m, 2, MidpointRounding.AwayFromZero));
    }
    public static string? Validation(decimal lot, int trades) => lot <= 0 || decimal.Round(lot, 2) != lot
        ? "Largest lot per alert must be above 0, with no more than two decimal places."
        : trades is < 1 or > 500 ? "Most trades per hour must be between 1 and 500." : null;
    public static string? LotRefusal(decimal planned, decimal largest) => planned > largest
        ? $"This alert would open {planned.ToString("0.00", CultureInfo.InvariantCulture)} lots; this bot allows at most {largest.ToString("0.00", CultureInfo.InvariantCulture)} per alert." : null;
    public static string? HourRefusal(int opened, int planned, int limit) => opened >= limit
        ? $"This bot has opened {opened} trades in the last hour, its limit."
        : opened + planned > limit ? $"This alert would open {planned} trades; this bot has opened {opened} in the last hour and allows at most {limit}." : null;
}
