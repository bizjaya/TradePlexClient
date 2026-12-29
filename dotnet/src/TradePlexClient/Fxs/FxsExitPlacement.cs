namespace TradePlex.Fxs;

/// <summary>
/// Where a side's exits sit. Each side has a TP, an SL and a TS, each <see cref="FxsNotch.Off"/>, <see cref="FxsNotch.Virtual"/>
/// (the EA closes the set when the price reaches the level) or <see cref="FxsNotch.Hard"/> (the level sits on the order at the
/// broker). A hard TP is the order's TP field; a hard SL and a hard TS both use the order's SL field (<see cref="SlField"/>). The
/// SL has a switch of its own (unset reads hard); the TP and TS follow the side's trailing switch: trailing on, the TP is where
/// trailing starts and the TS sits at the broker; trailing off, the TP sits at the broker and there is no TS. CONT keeps all three
/// virtual. Facts only: no words.
/// </summary>
public static class FxsExitPlacement
{
    /// <summary>Which exit a settings key names: the exit itself (SL), its percent (SLP), a side's percent (BSLP, SSLP) or a side's
    /// hard switch (HRSL, BHRSL, SHRSL), in any case and with spaces around it ignored. SL and SLP name the SL, TS and TSP the TS;
    /// every other key names the TP.</summary>
    public static FxsExit ExitOf(string? key)
    {
        var text = key?.Trim().ToUpperInvariant() ?? "";
        if (text.Length > 3 && text[0] is 'B' or 'S') text = text.Substring(1);
        if (text.StartsWith("HR", StringComparison.Ordinal)) text = text.Substring(2);
        return text switch
        {
            "SL" or "SLP" => FxsExit.SL,
            "TS" or "TSP" => FxsExit.TS,
            _ => FxsExit.TP
        };
    }

    /// <summary>Whether the SL sits at the broker: its own switch, unset reads hard.</summary>
    public static bool HardSl(bool? hard) => hard ?? true;

    /// <summary>Whether the TP sits at the broker: with trailing off (or unset), on every method but CONT.</summary>
    public static bool HardTp(bool? trail, AMode? mode = null) => mode != AMode.CONT && trail != true;

    /// <summary>Whether the TS sits at the broker (in the order's SL field): with trailing on, on every method but CONT.</summary>
    public static bool HardTs(bool? trail, AMode? mode = null) => mode != AMode.CONT && trail == true;

    /// <summary>Whether an exit's stored switch reads hard: the SL's unset reads hard (<see cref="HardSl"/>), a TP's or TS's only
    /// true does.</summary>
    public static bool StoredHard(FxsExit exit, bool? hard) => exit == FxsExit.SL ? HardSl(hard) : hard == true;

    /// <summary>Whether an exit sits at the broker: the SL by its own switch, the TP and TS by the side's trailing switch and
    /// method (<see cref="HardTp"/>, <see cref="HardTs"/>).</summary>
    public static bool Hard(FxsExit exit, bool? trail, bool? hardSl, AMode? mode) => exit switch
    {
        FxsExit.SL => HardSl(hardSl),
        FxsExit.TS => HardTs(trail, mode),
        _ => HardTp(trail, mode)
    };

    /// <summary>An exit's notch: off without a percent above 0, else hard or virtual by its stored switch
    /// (<see cref="StoredHard"/>).</summary>
    public static FxsNotch Notch(FxsExit exit, decimal? percent, bool? hard) =>
        percent is not > 0m ? FxsNotch.Off : StoredHard(exit, hard) ? FxsNotch.Hard : FxsNotch.Virtual;

    /// <summary>Why <paramref name="choice"/> cannot be an exit's notch, given the side's TP and TS notches and its method, or
    /// <see cref="FxsNotchConflict.None"/>. Off always fits. A TS needs a TP (trailing starts at the TP) that is not hard (a hard TP
    /// closes the set at the broker, so trailing is off), and on CONT it cannot be hard (CONT picks its trades when it closes, so
    /// there is no SL field to hold its level). A hard TP needs the TS off (with trailing on the TP is where trailing starts), and
    /// on CONT it cannot be hard (there is no TP price to put in a TP field). The SL has no conflict.</summary>
    public static FxsNotchConflict Conflict(FxsExit exit, FxsNotch choice, FxsNotch tp, FxsNotch ts, AMode mode)
    {
        if (choice == FxsNotch.Off) return FxsNotchConflict.None;
        if (exit == FxsExit.TS)
        {
            if (tp == FxsNotch.Off) return FxsNotchConflict.TsNeedsTp;
            if (tp == FxsNotch.Hard) return FxsNotchConflict.TsNeedsTrailing;
            if (choice == FxsNotch.Hard && mode == AMode.CONT) return FxsNotchConflict.TsNoSlField;
            return FxsNotchConflict.None;
        }
        if (exit == FxsExit.TP && choice == FxsNotch.Hard)
        {
            if (ts != FxsNotch.Off) return FxsNotchConflict.TpNeedsTrailingOff;
            if (mode == AMode.CONT) return FxsNotchConflict.TpNoTpPrice;
        }
        return FxsNotchConflict.None;
    }

    /// <summary>The price an order's SL field holds for one set, or null for none: the hard SL's price
    /// (<paramref name="hardSl"/>, null when the SL is virtual or off); break-even's level (<paramref name="breakEven"/>, null until
    /// it arms) where there is no hard SL or the level is tighter (higher for a BUY, lower for a SELL); an armed hard TS's level
    /// (<paramref name="hardTs"/>, null when the TS is virtual, off or not armed) over both.</summary>
    public static decimal? SlField(bool buy, decimal? hardSl, decimal? breakEven, decimal? hardTs)
    {
        var field = hardSl;
        if (breakEven is { } level && (field is not { } held || (buy ? level > held : level < held))) field = level;
        return hardTs ?? field;
    }

    /// <summary>The tighter of two SL levels: the higher for a BUY, the lower for a SELL. An armed TS level never sits behind
    /// break-even's.</summary>
    public static decimal Tighter(bool buy, decimal a, decimal b) => buy ? Math.Max(a, b) : Math.Min(a, b);
}

/// <summary>A side's three exits.</summary>
public enum FxsExit
{
    /// <summary>The TP.</summary>
    TP,
    /// <summary>The SL.</summary>
    SL,
    /// <summary>The TS.</summary>
    TS
}

/// <summary>Where an exit sits (<see cref="FxsExitPlacement.Notch"/>); the numbers are the ones screens and checks carry.</summary>
public enum FxsNotch
{
    /// <summary>No exit.</summary>
    Off = 0,
    /// <summary>The EA closes the set when the price reaches the level.</summary>
    Virtual = 1,
    /// <summary>The level sits on the order at the broker.</summary>
    Hard = 2
}

/// <summary>Why a notch cannot be chosen (<see cref="FxsExitPlacement.Conflict"/>).</summary>
public enum FxsNotchConflict
{
    /// <summary>The notch fits.</summary>
    None,
    /// <summary>A TS with the TP off: trailing starts at the TP.</summary>
    TsNeedsTp,
    /// <summary>A TS with a hard TP: the hard TP closes the set at the broker, so trailing is off.</summary>
    TsNeedsTrailing,
    /// <summary>A hard TS on CONT: CONT picks its trades when it closes, so no SL field holds the level.</summary>
    TsNoSlField,
    /// <summary>A hard TP with the TS on: with trailing on, the TP is where trailing starts.</summary>
    TpNeedsTrailingOff,
    /// <summary>A hard TP on CONT: there is no TP price to put in a TP field.</summary>
    TpNoTpPrice
}
