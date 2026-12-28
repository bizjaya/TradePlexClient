using System.Globalization;
using System.Reflection;
using TradePlex.Fxs;
using Xunit;

namespace TradePlex.Tests;

/// <summary>The FXS method facts, break-even math and exit units give, case for case, the results of the server code they were
/// cut from (FxsRuleCases.txt holds that code's results over each input table).</summary>
public sealed class FxsRulesTests
{
    private static readonly CultureInfo Ci = CultureInfo.InvariantCulture;
    private static readonly Lazy<string[][]> Cases = new(LoadCases);

    private static string[][] LoadCases()
    {
        using var stream = typeof(FxsRulesTests).Assembly.GetManifestResourceStream("FxsRuleCases.txt")
            ?? throw new InvalidOperationException("FxsRuleCases.txt is not embedded.");
        using var reader = new StreamReader(stream);
        var rows = new List<string[]>();
        while (reader.ReadLine() is { } line)
            if (line.Length > 0 && line[0] != '#') rows.Add(line.Split('|'));
        return rows.ToArray();
    }

    private static AMode? M(string text) => text == "~" ? null : (AMode)byte.Parse(text, Ci);
    private static decimal? D(string text) => text == "~" ? null : decimal.Parse(text, NumberStyles.Float, Ci);
    private static decimal Dv(string text) => decimal.Parse(text, NumberStyles.Float, Ci);
    private static double Db(string text) => double.Parse(text, NumberStyles.Float, Ci);
    private static bool B(string text) => text == "T";
    private static bool? Bn(string text) => text == "~" ? null : B(text);
    private static int? I(string text) => text == "~" ? null : int.Parse(text, Ci);
    private static string? S(string text) => text == "~" ? null : text.Replace("\\p", "|");
    private static string Show(decimal? value) => value is null ? "~" : value.Value.ToString(Ci);
    private static string Show(bool value) => value ? "T" : "F";
    private static string Show(AMode? value) => value is null ? "~" : ((byte)value.Value).ToString(Ci);

    /// <summary>Runs every case of <paramref name="function"/>: the result fields (the last one, or the last
    /// <paramref name="results"/>) hold the expected result, written as the case file writes it.</summary>
    private static void Check(string function, Func<string[], string> actual, int results = 1)
    {
        var rows = Cases.Value.Where(x => x[0] == function).ToArray();
        Assert.NotEmpty(rows);
        var failures = rows.Select(x => (Row: x, Got: actual(x))).Where(x => x.Got != string.Join("|", x.Row.Skip(x.Row.Length - results)))
            .Select(x => $"{string.Join("|", x.Row)} got {x.Got}").ToArray();
        Assert.True(failures.Length == 0, $"{failures.Length} of {rows.Length} {function} cases differ:\n" + string.Join("\n", failures.Take(20)));
    }

    [Fact]
    public void MethodFactsMatch()
    {
        Check("Premium", x => Show(FxsMethodRules.Premium(M(x[1]))));
        Check("DemoOnly", x => Show(FxsMethodRules.DemoOnly(M(x[1]))));
        Check("IsSignalCopyMode", x => Show(FxsMethodRules.IsSignalCopy(M(x[1]))));
        Check("HasOwnExitsMode", x => Show(FxsMethodRules.HasOwnExits(M(x[1]))));
        Check("IsMartMode", x => Show(FxsMethodRules.IsMart(M(x[1]))));
        Check("IsSelectableMode", x => Show(FxsMethodRules.IsSelectable(M(x[1])!.Value)));
        Check("Effective", x => Show(FxsMethodRules.Effective(M(x[1]))));
        Check("IsLadder", x => Show(FxsMethodRules.IsLadder(M(x[1]))));
        Check("FixedRR", x => Show(FxsMethodRules.FixedRR(M(x[1]))));
        Check("IsDca", x => Show(FxsMethodRules.IsDca(M(x[1]))));
        Check("OpensOnHeldSide", x => Show(FxsMethodRules.OpensOnHeldSide(M(x[1]))));
        Check("KeepsSl", x => Show(FxsMethodRules.KeepsSl(M(x[1]), I(x[2]))));
        Check("MethodChanged", x => Show(FxsMethodRules.MethodChanged(M(x[1]), I(x[2]), M(x[3]), I(x[4]))));
    }

    [Fact]
    public void MethodsSentAsTextMatch()
    {
        Check("IsMartText", x => Show(FxsMethodRules.IsMart(S(x[1]))));
        Check("IsSignalCopyText", x => Show(FxsMethodRules.IsSignalCopy(S(x[1]))));
        Check("IsSelectableText", x => Show(FxsMethodRules.IsSelectable(S(x[1]))));
        Check("HasOwnExitsText", x => Show(FxsMethodRules.HasOwnExits(S(x[1]))));
    }

    [Fact]
    public void MethodListsMatch()
    {
        static string List(IEnumerable<AMode> modes) => string.Join(",", modes.Select(x => ((byte)x).ToString(Ci)));
        Check("Known", _ => List(FxsMethodRules.Known));
        Check("Selectable", _ => List(FxsMethodRules.Selectable));
        Assert.DoesNotContain(AMode.MART, FxsMethodRules.Known);
        Assert.DoesNotContain(AMode.COPY, FxsMethodRules.Selectable);
    }

    [Fact]
    public void OnlyFixdCopyHookStraAndDynmVersion2KeepAnSl()
    {
        foreach (var mode in Enum.GetValues(typeof(AMode)).Cast<AMode>())
        {
            var keeps = mode is AMode.FIXD or AMode.COPY or AMode.HOOK or AMode.STRA;
            Assert.Equal(keeps, FxsMethodRules.KeepsSl(mode));
            Assert.Equal(keeps || mode == AMode.DYNM, FxsMethodRules.KeepsSl(mode, 2));
        }
    }

    [Fact]
    public void BreakEvenMatches()
    {
        Check("Runs", x => Show(FxsBreakEvenMath.Runs(M(x[1]))));
        Check("Default", x =>
        {
            var (on, start) = FxsBreakEvenMath.Default(M(x[1]), D(x[2]), D(x[3]), D(x[4]));
            return Show(on) + "|" + Show(start);
        }, results: 2);
        Check("TpPct", x => Show(FxsBreakEvenMath.TpPct(M(x[1]), D(x[2]), D(x[3]), D(x[4]))));
        Check("PastTp", x => Show(FxsBreakEvenMath.PastTp(Bn(x[1]), D(x[2]), D(x[3]))));
        Check("Trigger", x => Show(FxsBreakEvenMath.Trigger(B(x[1]), Dv(x[2]), Dv(x[3]), Dv(x[4]))));
        Check("LockPct", x => Show(FxsBreakEvenMath.LockPct(B(x[1]))));
        Check("Lock", x => Show(FxsBreakEvenMath.Lock(B(x[1]), Dv(x[2]), Dv(x[3]), Dv(x[4]), B(x[5]))));
        Check("Level", x => Show(FxsBreakEvenMath.Level(B(x[1]), Dv(x[2]), Dv(x[3]), Dv(x[4]), Dv(x[5]), Dv(x[6]), Dv(x[7]), B(x[8]))));
    }

    [Fact]
    public void ExitUnitsMatch()
    {
        Check("FromShare", x => Show(FxsExitUnitMath.FromShare(Dv(x[1]), Dv(x[2]))));
        Check("ToShare", x => Show(FxsExitUnitMath.ToShare(Dv(x[1]), Dv(x[2]))));
        Check("Limit", x => Show(FxsExitUnitMath.Limit(Dv(x[1]))));
        Check("ExitLevel", x => Show(FxsExitUnitMath.Level(B(x[1]), Dv(x[2]), Dv(x[3]))));
        Check("TicketTp", x => FxsExitUnitMath.TicketTp(Db(x[1]), Db(x[2])).ToString("R", Ci));
    }

    [Fact]
    public void EveryCaseIsChecked()
    {
        var known = new HashSet<string>
        {
            "Premium", "DemoOnly", "IsSignalCopyMode", "HasOwnExitsMode", "IsMartMode", "IsSelectableMode", "Effective", "IsLadder",
            "FixedRR", "IsDca", "OpensOnHeldSide", "KeepsSl", "MethodChanged", "IsMartText", "IsSignalCopyText", "IsSelectableText",
            "HasOwnExitsText", "Known", "Selectable", "Runs", "Default", "TpPct", "PastTp", "Trigger", "LockPct", "Lock", "Level",
            "FromShare", "ToShare", "Limit", "ExitLevel", "TicketTp"
        };
        Assert.All(Cases.Value.Select(x => x[0]).Distinct(), x => Assert.Contains(x, known));
    }
}
