namespace TradePlex.Fxs;

/// <summary>
/// Break-even arithmetic, a setting per side on every method but STRA and CONT. Its start is a percent of price beyond the set's
/// average; once the price is that far beyond it, the SL field moves to the average plus costs, locked <see cref="LockPct"/> % of
/// the price further toward profit. A start of 0 is one SL distance from the trade's own SL. Arithmetic only: no words, no gates.
/// </summary>
public static class FxsBreakEvenMath
{
    /// <summary>The lock past the average plus costs, a percent of the closing price.</summary>
    public const decimal DefaultLockPct = 0.01m;

    /// <summary>The lock on a crypto symbol.</summary>
    public const decimal CryptoLockPct = 0.05m;

    /// <summary>DYNM's default start: this share of its TP %.</summary>
    public const decimal DynmShare = 0.7m;

    /// <summary>FIXD's default start, a percent of price.</summary>
    public const decimal FixdStart = 0.5m;

    /// <summary>The lock percent for a symbol: <see cref="CryptoLockPct"/> on a crypto symbol, else <see cref="DefaultLockPct"/>.</summary>
    public static decimal LockPct(bool crypto) => crypto ? CryptoLockPct : DefaultLockPct;

    /// <summary>Whether a method runs break-even: every method but STRA and CONT (unset reads WDCA).</summary>
    public static bool Runs(AMode? mode) => FxsMethodRules.Effective(mode) is not (AMode.STRA or AMode.CONT);

    /// <summary>A method's default switch and start: FIXD on at 0.5 % (0 when its TP is at or below 0.5 % or its ratio is 1 or
    /// less); COPY and HOOK on at 0; DYNM on at 70 % of its TP %, rounded to 6 places; every other method off with no start.</summary>
    public static (bool On, decimal? Start) Default(AMode? mode, decimal? tpp, decimal? slp, decimal? ratio = null) => FxsMethodRules.Effective(mode) switch
    {
        AMode.FIXD => (true, TpPct(mode, tpp, slp, ratio) is > 0m and <= FixdStart || ratio is > 0m and <= 1m ? 0m : FixdStart),
        AMode.COPY or AMode.HOOK => (true, 0m),
        AMode.DYNM => (true, Math.Round(DynmShare * Positive(tpp), 6)),
        _ => (false, null)
    };

    /// <summary>A side's TP as a percent of price: FIXD's SL % times its ratio, every other method's TP %; null without a TP.
    /// Only a mode sent as FIXD reads the ratio (an unset mode reads the TP %).</summary>
    public static decimal? TpPct(AMode? mode, decimal? tpp, decimal? slp, decimal? ratio) =>
        mode == AMode.FIXD ? Positive(slp) > 0m && ratio is > 0m ? Positive(slp) * ratio.Value : null
            : Positive(tpp) > 0m ? Positive(tpp) : null;

    /// <summary>Switched on with a start above 0 that is at or past the TP.</summary>
    public static bool PastTp(bool? on, decimal? start, decimal? tpPct) => on == true && start is > 0m && tpPct is > 0m && start >= tpPct;

    /// <summary>What is wrong with a side's break-even start, checked before a save: <see cref="FxsBreakEvenFault.StartOutOfRange"/>
    /// when it is below 0 or at or above 100 % of price (an unset start fits), else <see cref="FxsBreakEvenFault.StartPastTp"/> when
    /// it is at or past the TP (<see cref="PastTp"/>: switched on, a start above 0 and a TP), else
    /// <see cref="FxsBreakEvenFault.None"/>. A switch that is off, or a start of 0, is never past the TP.</summary>
    public static FxsBreakEvenFault StartFault(bool? on, decimal? start, decimal? tpPct) =>
        start is < 0m or >= 100m ? FxsBreakEvenFault.StartOutOfRange
            : PastTp(on, start, tpPct) ? FxsBreakEvenFault.StartPastTp : FxsBreakEvenFault.None;

    /// <summary>The price at which break-even arms for a set, or 0 when it cannot: <paramref name="startPct"/> % of price beyond the
    /// average, or with a start of 0 one SL distance beyond it (<paramref name="slPrice"/>, the trade's own SL; 0 = none).</summary>
    public static decimal Trigger(bool buy, decimal average, decimal startPct, decimal slPrice = 0m)
    {
        if (average <= 0m || startPct < 0m) return 0m;
        var distance = startPct > 0m ? average * startPct / 100m : slPrice > 0m ? Math.Abs(average - slPrice) : 0m;
        if (distance <= 0m) return 0m;
        return buy ? average + distance : average - distance;
    }

    /// <summary>The SL field break-even holds for one set: 0 until the best price since the set opened (the bid for a BUY, the ask
    /// for a SELL) reaches <see cref="Trigger"/>, then the average plus <paramref name="costPerUnit"/> (commission and swap so far,
    /// per unit of price, against the side) locked by <see cref="Lock"/>; 0 too when that level would not sit behind the price.</summary>
    public static decimal Level(bool buy, decimal average, decimal best, decimal startPct, decimal slPrice, decimal costPerUnit,
        decimal tick, bool crypto)
    {
        var trigger = Trigger(buy, average, startPct, slPrice);
        if (trigger <= 0m || best <= 0m || (buy ? best < trigger : best > trigger)) return 0m;
        var level = Lock(buy, buy ? average + costPerUnit : average - costPerUnit, best, tick, crypto);
        return level > 0m && (buy ? best > level : best < level) ? level : 0m;
    }

    /// <summary>Where every break-even puts the SL: the zero point (<paramref name="zero"/>, the average plus costs) plus
    /// <see cref="LockPct"/> % of the closing price, toward profit, rounded toward profit to <paramref name="tick"/> (BUY up,
    /// SELL down; a tick of 0 or less leaves it unrounded). 0 without a zero point or a price.</summary>
    public static decimal Lock(bool buy, decimal zero, decimal close, decimal tick, bool crypto)
    {
        if (zero <= 0m || close <= 0m) return 0m;
        var raw = buy ? zero + close * LockPct(crypto) / 100m : zero - close * LockPct(crypto) / 100m;
        if (tick <= 0m) return raw;
        var ticks = raw / tick;
        return (buy ? decimal.Ceiling(ticks) : decimal.Floor(ticks)) * tick;
    }

    private static decimal Positive(decimal? value) => value is > 0m ? value.Value : 0m;
}

/// <summary>What is wrong with a side's break-even start (<see cref="FxsBreakEvenMath.StartFault"/>).</summary>
public enum FxsBreakEvenFault
{
    /// <summary>The start fits.</summary>
    None,
    /// <summary>The start is below 0 or at or above 100 % of price.</summary>
    StartOutOfRange,
    /// <summary>Switched on, the start is at or past the TP.</summary>
    StartPastTp
}
