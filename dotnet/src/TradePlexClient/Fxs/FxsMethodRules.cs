namespace TradePlex.Fxs;

/// <summary>
/// The FXS method facts: what each <see cref="AMode"/> is and lets a side do. Facts only: no words, no account or version gates.
/// FIXD, COPY, HOOK and STRA keep a method SL; DYNM keeps one only at version 2; the DCA methods never keep one.
/// </summary>
public static class FxsMethodRules
{
    private static readonly AMode[] AllModes = Enum.GetValues(typeof(AMode)).Cast<AMode>().ToArray();

    /// <summary>Every FXS method, MART (the spot method) left out, in number order.</summary>
    public static readonly IReadOnlyList<AMode> Known = Array.AsReadOnly(AllModes.Where(x => x != AMode.MART).ToArray());

    /// <summary>Every method a member, a bot or an admin may choose (<see cref="IsSelectable(AMode)"/>), in number order.</summary>
    public static readonly IReadOnlyList<AMode> Selectable = Array.AsReadOnly(AllModes.Where(IsSelectable).ToArray());

    /// <summary>Whether a method sent as text or a number is the spot method MART (its name, any case, or 10).</summary>
    public static bool IsMart(string? method) => method?.Trim() is { } text
        && (text.Equals(nameof(AMode.MART), StringComparison.OrdinalIgnoreCase) || int.TryParse(text, out var number) && number == (int)AMode.MART);

    /// <summary>Whether a method is the spot method MART.</summary>
    public static bool IsMart(AMode? mode) => mode == AMode.MART;

    /// <summary>Straddle and Dynamic.</summary>
    public static bool Premium(AMode? mode) => mode is AMode.STRA or AMode.DYNM;

    /// <summary>The methods that run on demo accounts only: Straddle, Dynamic and Bounded ladder.</summary>
    public static bool DemoOnly(AMode? mode) => Premium(mode) || mode == AMode.BNDD;

    /// <summary>The signal copies: COPY and HOOK.</summary>
    public static bool IsSignalCopy(AMode? mode) => mode is AMode.COPY or AMode.HOOK;

    /// <summary><see cref="IsSignalCopy(AMode?)"/> for a method sent by its name or number.</summary>
    public static bool IsSignalCopy(string? mode) => Parse(mode) is { } parsed && IsSignalCopy(parsed);

    /// <summary>A method a member, a bot or an admin may choose: defined, not NONE, not MART and not a signal copy.</summary>
    public static bool IsSelectable(AMode mode) => Enum.IsDefined(typeof(AMode), mode) && mode is not (AMode.NONE or AMode.MART) && !IsSignalCopy(mode);

    /// <summary><see cref="IsSelectable(AMode)"/> for a method sent by its name or number.</summary>
    public static bool IsSelectable(string? mode) => Parse(mode) is { } parsed && IsSelectable(parsed);

    /// <summary>The methods whose trades carry exits of their own: FIXD, STRA and the signal copies.</summary>
    public static bool HasOwnExits(AMode? mode) => mode is AMode.FIXD or AMode.STRA || IsSignalCopy(mode);

    /// <summary><see cref="HasOwnExits(AMode?)"/> for a method sent by its name or number.</summary>
    public static bool HasOwnExits(string? mode) => Parse(mode) is { } parsed && HasOwnExits(parsed);

    /// <summary>A side's method as the EA reads it: unset or NONE is WDCA.</summary>
    public static AMode Effective(AMode? mode) => mode is null or AMode.NONE ? AMode.WDCA : mode.Value;

    /// <summary>Whether the method keeps a loss SL: FIXD, COPY, HOOK and STRA always, DYNM at version 2, the rest never.</summary>
    public static bool KeepsSl(AMode? mode, int? dynmVersion = null) => Effective(mode) is AMode.FIXD or AMode.COPY or AMode.HOOK or AMode.STRA
        || Effective(mode) == AMode.DYNM && dynmVersion == 2;

    /// <summary>Whether a side's method changed: another effective method, or DYNM at another version (unset reads 1).</summary>
    public static bool MethodChanged(AMode? previous, int? previousVersion, AMode? next, int? nextVersion) =>
        Effective(previous) != Effective(next) || Effective(next) == AMode.DYNM && (previousVersion ?? 1) != (nextVersion ?? 1);

    /// <summary>The methods that ladder: WDCA, GDCA, GRID, CONT, DYNM and BNDD (unset reads WDCA).</summary>
    public static bool IsLadder(AMode? mode) => Effective(mode) is AMode.WDCA or AMode.GDCA or AMode.GRID or AMode.CONT or AMode.DYNM or AMode.BNDD;

    /// <summary>One trade with its own SL and a TP at the SL times the ratio, never added to: FIXD.</summary>
    public static bool FixedRR(AMode? mode) => Effective(mode) is AMode.FIXD;

    /// <summary>The DCA methods: WDCA, GDCA, GRID and BNDD (unset reads WDCA).</summary>
    public static bool IsDca(AMode? mode) => Effective(mode) is AMode.WDCA or AMode.GDCA or AMode.GRID or AMode.BNDD;

    /// <summary>Whether the method may open another trade on a side that already holds one: GRID and the signal copies.</summary>
    public static bool OpensOnHeldSide(AMode? mode) => Effective(mode) == AMode.GRID || IsSignalCopy(mode);

    private static AMode? Parse(string? mode) => mode is not null && Enum.TryParse<AMode>(mode, true, out var parsed) ? parsed : null;
}
