using System.Globalization;
using TradePlex.Fxs;
using Xunit;

namespace TradePlex.Tests;

/// <summary>The FXS side checks, the break-even start check, the cent currency, the exit sets and the exit placement give, case for
/// case, the results of the server code they were cut from (FxsSideRuleCases.txt holds that code's results over each input table).</summary>
public sealed class FxsSideRulesTests
{
    private static readonly CultureInfo Ci = CultureInfo.InvariantCulture;
    private static readonly Lazy<string[][]> Cases = new(LoadCases);

    private static string[][] LoadCases()
    {
        using var stream = typeof(FxsSideRulesTests).Assembly.GetManifestResourceStream("FxsSideRuleCases.txt")
            ?? throw new InvalidOperationException("FxsSideRuleCases.txt is not embedded.");
        using var reader = new StreamReader(stream);
        var rows = new List<string[]>();
        while (reader.ReadLine() is { } line)
            if (line.Length > 0 && line[0] != '#') rows.Add(line.Split('|'));
        return rows.ToArray();
    }

    private static AMode? M(string text) => text == "~" ? null : (AMode)byte.Parse(text, Ci);
    private static AMode Mv(string text) => (AMode)byte.Parse(text, Ci);
    private static decimal? D(string text) => text == "~" ? null : decimal.Parse(text, NumberStyles.Float, Ci);
    private static bool B(string text) => text == "T";
    private static bool? Bn(string text) => text == "~" ? null : B(text);
    private static int? I(string text) => text == "~" ? null : int.Parse(text, Ci);
    private static string? S(string text) => text == "~" ? null : text.Replace("\\t", "\t").Replace("\\n", "\n").Replace("\\p", "|");
    private static FxsExit E(string text) => (FxsExit)Enum.Parse(typeof(FxsExit), text);
    private static FxsNotch N(string text) => (FxsNotch)int.Parse(text, Ci);
    private static string Show(bool value) => value ? "T" : "F";

    /// <summary>Runs every case of <paramref name="function"/>: the last field holds the expected result.</summary>
    private static void Check(string function, Func<string[], string> actual)
    {
        var rows = Cases.Value.Where(x => x[0] == function).ToArray();
        Assert.NotEmpty(rows);
        var failures = rows.Select(x => (Row: x, Got: actual(x))).Where(x => x.Got != x.Row[x.Row.Length - 1])
            .Select(x => $"{string.Join("|", x.Row)} got {x.Got}").ToArray();
        Assert.True(failures.Length == 0, $"{failures.Length} of {rows.Length} {function} cases differ:\n" + string.Join("\n", failures.Take(20)));
    }

    [Fact]
    public void SideChecksMatch()
    {
        Check("HasTp", x => Show(FxsSideChecks.HasTp(M(x[1]), D(x[2]), D(x[3]), D(x[4]))));
        Check("MissingTpOrTs", x => Show(FxsSideChecks.MissingTpOrTs(M(x[1]), I(x[2]), D(x[3]), D(x[4]))));
        Check("TsWithoutTp", x => Show(FxsSideChecks.TsWithoutTp(M(x[1]), D(x[2]), D(x[3]), D(x[4]), D(x[5]))));
        Check("FixdIncomplete", x => Show(FxsSideChecks.FixdIncomplete(M(x[1]), D(x[2]), D(x[3]), D(x[4]))));
    }

    [Fact]
    public void OnlyStraAndDynmBelowVersion2NeedATpAndATs()
    {
        foreach (var mode in Enum.GetValues(typeof(AMode)).Cast<AMode>())
            foreach (var version in new int?[] { null, 1, 2, 3 })
                Assert.Equal(mode == AMode.STRA || mode == AMode.DYNM && version != 2, FxsSideChecks.NeedsTpAndTs(mode, version));
        Assert.False(FxsSideChecks.NeedsTpAndTs(null, null));
        Assert.False(FxsSideChecks.MissingTpOrTs(AMode.STRA, null, 1m, 0.5m));
        Assert.True(FxsSideChecks.MissingTpOrTs(AMode.DYNM, 1, 1m, null));
        Assert.False(FxsSideChecks.MissingTpOrTs(AMode.DYNM, 2, null, null));
    }

    [Fact]
    public void FixdNeedsAnSlARatioAndARiskInRange()
    {
        Assert.False(FxsSideChecks.FixdIncomplete(AMode.FIXD, 1m, 2m, 100m));
        Assert.True(FxsSideChecks.FixdIncomplete(AMode.FIXD, 1m, 2m, 100.01m));
        Assert.True(FxsSideChecks.FixdIncomplete(AMode.FIXD, 0m, 2m, 1m));
        Assert.True(FxsSideChecks.FixdIncomplete(AMode.FIXD, 1m, null, 1m));
        Assert.True(FxsSideChecks.FixdIncomplete(AMode.FIXD, 1m, 2m, 0m));
        Assert.False(FxsSideChecks.FixdIncomplete(AMode.WDCA, null, null, null));
        Assert.True(FxsSideChecks.TsWithoutTp(AMode.FIXD, 2m, 0.5m, 1m, null));
        Assert.False(FxsSideChecks.TsWithoutTp(AMode.FIXD, null, 0.5m, 1m, 2m));
    }

    [Fact]
    public void BreakEvenStartMatches()
    {
        Check("BreakEvenStart", x => FxsBreakEvenMath.StartFault(Bn(x[1]), D(x[2]), D(x[3])).ToString());
        Assert.Equal(FxsBreakEvenFault.StartOutOfRange, FxsBreakEvenMath.StartFault(true, 100m, null));
        Assert.Equal(FxsBreakEvenFault.StartOutOfRange, FxsBreakEvenMath.StartFault(false, -0.1m, null));
        Assert.Equal(FxsBreakEvenFault.StartPastTp, FxsBreakEvenMath.StartFault(true, 1m, 1m));
        Assert.Equal(FxsBreakEvenFault.None, FxsBreakEvenMath.StartFault(true, 0.9m, 1m));
        Assert.Equal(FxsBreakEvenFault.None, FxsBreakEvenMath.StartFault(false, 2m, 1m));
        Assert.Equal(FxsBreakEvenFault.None, FxsBreakEvenMath.StartFault(true, 0m, 1m));
    }

    [Fact]
    public void CentCurrencyMatches()
    {
        Check("Cent", _ => FxsAccountCurrency.Cent);
        Check("IsCent", x => Show(FxsAccountCurrency.IsCent(S(x[1]))));
    }

    [Fact]
    public void ExitSetsMatch()
    {
        Check("SetKind", x => FxsExitSets.KindOf(M(x[1])).ToString());
        Assert.Equal(FxsSetKind.Trade, FxsExitSets.KindOf(AMode.CONT));
        Assert.Equal(FxsSetKind.Whole, FxsExitSets.KindOf(null));
        Assert.Equal(FxsSetKind.Group, FxsExitSets.KindOf(AMode.GDCA));
    }

    [Fact]
    public void ExitPlacementMatches()
    {
        Check("ExitOf", x => FxsExitPlacement.ExitOf(S(x[1])).ToString());
        Check("HardSl", x => Show(FxsExitPlacement.HardSl(Bn(x[1]))));
        Check("HardTp", x => Show(FxsExitPlacement.HardTp(Bn(x[1]), M(x[2]))));
        Check("HardTs", x => Show(FxsExitPlacement.HardTs(Bn(x[1]), M(x[2]))));
        Check("StoredHard", x => Show(FxsExitPlacement.StoredHard(E(x[1]), Bn(x[2]))));
        Check("Notch", x => ((int)FxsExitPlacement.Notch(E(x[1]), D(x[2]), Bn(x[3]))).ToString(Ci));
        Check("Hard", x => Show(FxsExitPlacement.Hard(E(x[1]), Bn(x[2]), Bn(x[3]), M(x[4]))));
        Check("Conflict", x => FxsExitPlacement.Conflict(E(x[1]), N(x[2]), N(x[3]), N(x[4]), Mv(x[5])).ToString());
    }

    [Fact]
    public void AHardSlAndAHardTsShareTheOrdersSlField()
    {
        // No hard SL: break-even's level, once armed; an armed hard TS's level over it.
        Assert.Null(FxsExitPlacement.SlField(true, null, null, null));
        Assert.Equal(1.10m, FxsExitPlacement.SlField(true, null, 1.10m, null));
        Assert.Equal(1.12m, FxsExitPlacement.SlField(true, null, 1.10m, 1.12m));
        // A hard SL holds the field until break-even is tighter: higher for a BUY, lower for a SELL.
        Assert.Equal(1.09m, FxsExitPlacement.SlField(true, 1.09m, 1.08m, null));
        Assert.Equal(1.10m, FxsExitPlacement.SlField(true, 1.09m, 1.10m, null));
        Assert.Equal(1.11m, FxsExitPlacement.SlField(false, 1.11m, 1.12m, null));
        Assert.Equal(1.10m, FxsExitPlacement.SlField(false, 1.11m, 1.10m, null));
        Assert.Equal(1.11m, FxsExitPlacement.SlField(false, 1.11m, 1.11m, null));
        Assert.Equal(1.05m, FxsExitPlacement.SlField(false, 1.11m, 1.10m, 1.05m));
        Assert.Equal(1.10m, FxsExitPlacement.Tighter(true, 1.10m, 1.09m));
        Assert.Equal(1.09m, FxsExitPlacement.Tighter(false, 1.10m, 1.09m));
        // A hard TP is the TP field; trailing on moves the TS to the broker and keeps the TP virtual; CONT keeps both virtual.
        Assert.True(FxsExitPlacement.HardTp(false));
        Assert.False(FxsExitPlacement.HardTs(false));
        Assert.False(FxsExitPlacement.HardTp(true));
        Assert.True(FxsExitPlacement.HardTs(true));
        Assert.False(FxsExitPlacement.HardTp(false, AMode.CONT));
        Assert.False(FxsExitPlacement.HardTs(true, AMode.CONT));
        Assert.True(FxsExitPlacement.HardSl(null));
    }

    [Fact]
    public void EveryCaseIsChecked()
    {
        var known = new HashSet<string>
        {
            "HasTp", "MissingTpOrTs", "TsWithoutTp", "FixdIncomplete", "BreakEvenStart", "Cent", "IsCent", "SetKind", "ExitOf",
            "HardSl", "HardTp", "HardTs", "StoredHard", "Notch", "Hard", "Conflict"
        };
        Assert.All(Cases.Value.Select(x => x[0]).Distinct(), x => Assert.Contains(x, known));
    }
}
