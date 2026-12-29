namespace TradePlex.Fxs;

/// <summary>
/// The method checks one side's settings pass before a save, as facts: each says whether one rule is broken. A save runs them in
/// this order, the BUY side before the SELL side at each step: <see cref="MissingTpOrTs"/>; <see cref="TsWithoutTp"/>; the TS
/// limit (<see cref="FxsExitUnitMath.Limit"/>); the break-even start (<see cref="FxsBreakEvenMath.StartFault"/>);
/// <see cref="FixdIncomplete"/>. The first broken rule is the answer. Facts only: no words, no account or version gates.
/// </summary>
public static class FxsSideChecks
{
    /// <summary>Whether a side has a TP: FIXD's is its SL % times its reward ratio, both above 0; every other method's is its TP %
    /// above 0 (an unset method is not FIXD).</summary>
    public static bool HasTp(AMode? mode, decimal? tpp, decimal? slp, decimal? ratio) =>
        mode == AMode.FIXD ? Positive(slp) > 0m && ratio is > 0m : Positive(tpp) > 0m;

    /// <summary>Whether a method needs a TP and a TS above 0: STRA, and DYNM at every version but 2 (an unset version reads 1;
    /// DYNM version 2 needs neither).</summary>
    public static bool NeedsTpAndTs(AMode? mode, int? dynmVersion) =>
        FxsMethodRules.Premium(mode) && !(mode == AMode.DYNM && dynmVersion == 2);

    /// <summary>The first check: a method that needs a TP and a TS (<see cref="NeedsTpAndTs"/>) with a TP % or a TS % that is not
    /// above 0.</summary>
    public static bool MissingTpOrTs(AMode? mode, int? dynmVersion, decimal? tpp, decimal? tsp) =>
        NeedsTpAndTs(mode, dynmVersion) && (tpp is not > 0m || tsp is not > 0m);

    /// <summary>The second check: a TS % above 0 on a side with no TP (<see cref="HasTp"/>); the TS trails from the TP.</summary>
    public static bool TsWithoutTp(AMode? mode, decimal? tpp, decimal? tsp, decimal? slp, decimal? ratio) =>
        Positive(tsp) > 0m && !HasTp(mode, tpp, slp, ratio);

    /// <summary>The last check: a FIXD side without an SL % above 0, a reward ratio above 0 and a risk per trade above 0 % and at
    /// most 100 % (a missing value counts as not above 0).</summary>
    public static bool FixdIncomplete(AMode? mode, decimal? slp, decimal? ratio, decimal? risk) =>
        mode == AMode.FIXD && (Positive(slp) <= 0m || ratio is not > 0m || risk is not > 0m or > 100m);

    private static decimal Positive(decimal? value) => value is > 0m ? value.Value : 0m;
}
