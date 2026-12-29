namespace TradePlex.Fxs;

/// <summary>
/// Which set a side's exits measure, by its method: the whole side as one set, one set per group, or one set per trade. A set's SL
/// is measured from its base: the lot-weighted average of its trades for <see cref="FxsSetKind.Whole"/> and
/// <see cref="FxsSetKind.Group"/> (a trade with no group is a set of its own), the trade's own fill for
/// <see cref="FxsSetKind.Trade"/>. Facts only.
/// </summary>
public static class FxsExitSets
{
    /// <summary>The sets a method's exits measure: WDCA, DYNM and BNDD the whole side; GDCA one per group; every other method (GRID,
    /// CONT, FIXD, COPY, HOOK, STRA and any number that is not a method) one per trade. Unset or NONE reads WDCA.</summary>
    public static FxsSetKind KindOf(AMode? mode) => FxsMethodRules.Effective(mode) switch
    {
        AMode.WDCA or AMode.DYNM or AMode.BNDD => FxsSetKind.Whole,
        AMode.GDCA => FxsSetKind.Group,
        _ => FxsSetKind.Trade
    };
}

/// <summary>How a side's trades form sets for their exits (<see cref="FxsExitSets.KindOf"/>).</summary>
public enum FxsSetKind
{
    /// <summary>The whole side is one set.</summary>
    Whole,
    /// <summary>One set per group; a trade with no group is a set of its own.</summary>
    Group,
    /// <summary>One set per trade.</summary>
    Trade
}
