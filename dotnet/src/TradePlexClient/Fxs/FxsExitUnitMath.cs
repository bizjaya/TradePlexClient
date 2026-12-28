namespace TradePlex.Fxs;

/// <summary>
/// The TS as a percent of price, and its conversion to and from a share of the TP (the unit older EAs read). Arithmetic only.
/// </summary>
public static class FxsExitUnitMath
{
    /// <summary>A TS given as a share of the TP (percent of the TP) as a percent of price.</summary>
    public static decimal FromShare(decimal share, decimal tp) => share * tp / 100m;

    /// <summary>A TS given as a percent of price as a share of the TP; 0 without a TP.</summary>
    public static decimal ToShare(decimal percent, decimal tp) => tp > 0m ? percent / tp * 100m : 0m;

    /// <summary>The largest TS (a percent of price) whose first level stays beyond the average: 100 x TP / (100 + TP); 0 without a TP.</summary>
    public static decimal Limit(decimal tp) => tp > 0m ? 100m * tp / (100m + tp) : 0m;

    /// <summary>The TS level <paramref name="tsp"/> % of price behind the best price: below it for a BUY, above it for a SELL.</summary>
    public static decimal Level(bool buy, decimal best, decimal tsp) => best * (1m + (buy ? -tsp : tsp) / 100m);

    /// <summary>A ticket's TP as a percent of its fill price; 0 without a fill or a TP price.</summary>
    public static double TicketTp(double fill, double tp) => fill > 0d && tp > 0d ? Math.Abs(tp - fill) / fill * 100d : 0d;
}
