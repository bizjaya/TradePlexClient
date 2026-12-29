using System.Reflection;
using TradePlex.Fxs.Wire;
using Xunit;

namespace TradePlex.Tests;

/// <summary>The FXS sync wire names: each group lists every name it declares, once, and the spec's FXS enums only use values
/// the wire groups carry.</summary>
public sealed class FxsWireTests
{
    private static readonly Type[] Groups = typeof(Route).Assembly.GetTypes()
        .Where(x => x.Namespace == "TradePlex.Fxs.Wire" && x.IsClass && x.IsAbstract && x.IsSealed && x.IsPublic).ToArray();

    private static string[] Consts(Type group) => group.GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(x => x.IsLiteral && x.FieldType == typeof(string)).Select(x => (string)x.GetRawConstantValue()!).ToArray();

    private static IReadOnlyList<string> All(Type group) =>
        (IReadOnlyList<string>)(group.GetField("All", BindingFlags.Public | BindingFlags.Static)?.GetValue(null)
            ?? throw new InvalidOperationException(group.Name + " has no All list."));

    [Fact]
    public void EveryGroupIsThere()
    {
        var expected = new[]
        {
            "Route", "Header", "SyncRequest", "SyncReply", "Order", "Position", "Pair", "Quote", "AccountSettings", "SymbolSettings",
            "FinSide", "FinSettings", "NewsPlan", "NewsEvent", "Calendar", "CalendarEvent", "TickChunk", "Tick", "Verb", "OrderStatus",
            "SignalState", "OrderType", "Direction", "OrderKind", "CloseReason", "CloseSource", "AccountMode"
        };
        Assert.Equal(expected.OrderBy(x => x), Groups.Select(x => x.Name).OrderBy(x => x));
    }

    [Fact]
    public void EachListHoldsEveryConstOnceAndNothingElse()
    {
        foreach (var group in Groups)
        {
            var all = All(group);
            var consts = Consts(group);
            Assert.True(all.Count == all.Distinct(StringComparer.Ordinal).Count(), group.Name + " lists a name twice.");
            Assert.True(consts.Length == consts.Distinct(StringComparer.Ordinal).Count(), group.Name + " declares a value twice.");
            Assert.True(new HashSet<string>(all, StringComparer.Ordinal).SetEquals(consts),
                $"{group.Name}: consts and All differ ({string.Join(", ", consts.Except(all).Concat(all.Except(consts)))}).");
            Assert.All(all, x => Assert.False(string.IsNullOrWhiteSpace(x)));
        }
    }

    [Fact]
    public void TheNamesNeverCarryABrand()
    {
        var words = new[] { "FinCopy", "FinQuest", "TradePlex", "Plex" };
        foreach (var group in Groups)
            Assert.All(Consts(group), x => Assert.DoesNotContain(words, w => x.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0));
        Assert.Equal("X-Terminal-Key", Header.TerminalKey);
    }

    [Fact]
    public void TheSpecEnumsUseOnlyWireValues()
    {
        static void Within<T>(IReadOnlyList<string> wire, params string[] serverOnly) where T : struct, Enum =>
            Assert.All(Enum.GetNames(typeof(T)).Except(serverOnly), x => Assert.Contains(x, wire));
        Within<FxsOrderAction>(Verb.All);
        Within<FxsOrderStatus>(OrderStatus.All);
        Within<FxsOrderKind>(OrderKind.All);
        Within<FxsOrderType>(OrderType.All);
        Within<FxsSignalStatus>(SignalState.All);
        Within<FxsCloseReason>(CloseReason.All);
    }

    [Fact]
    public void EveryKeySaysWhatKindOfValueItCarries()
    {
        // A server sends exactly what the EA reads: each key's summary says whether its value is a number, an enum number,
        // a name (text), true or false, a list or an object. The value groups (Verb ...) are names themselves.
        var path = Path.ChangeExtension(typeof(Route).Assembly.Location, ".xml");
        Assert.True(File.Exists(path), "The package's XML documentation is missing: " + path);
        var docs = System.Xml.Linq.XDocument.Load(path).Descendants("member")
            .ToDictionary(x => (string)x.Attribute("name")!, x => x.Element("summary")?.ToString() ?? "", StringComparer.Ordinal);
        var keyGroups = new[]
        {
            typeof(SyncRequest), typeof(SyncReply), typeof(Order), typeof(Position), typeof(Pair), typeof(Quote),
            typeof(AccountSettings), typeof(SymbolSettings), typeof(FinSide), typeof(FinSettings), typeof(NewsPlan),
            typeof(NewsEvent), typeof(Calendar), typeof(CalendarEvent), typeof(TickChunk), typeof(Tick)
        };
        foreach (var group in keyGroups)
            foreach (var field in group.GetFields(BindingFlags.Public | BindingFlags.Static).Where(x => x.IsLiteral))
            {
                Assert.True(docs.TryGetValue($"F:{group.FullName}.{field.Name}", out var summary), $"{group.Name}.{field.Name} has no summary.");
                Assert.Contains(" Value: ", summary);
            }
        Assert.Contains("cref=\"T:TradePlex.AMode\"", docs["F:TradePlex.Fxs.Wire.SymbolSettings.BuyMethod"]);
        Assert.Contains("number from the server", docs["F:TradePlex.Fxs.Wire.SymbolSettings.BuyMethod"]);
        Assert.Contains("a RebalanceMode number", docs["F:TradePlex.Fxs.Wire.AccountSettings.RebalanceMode"]);
        Assert.Contains("cref=\"T:TradePlex.Fxs.Wire.Verb\"", docs["F:TradePlex.Fxs.Wire.Order.Action"]);
    }

    [Fact]
    public void TheRoutesComposeFromTheirSegments()
    {
        Assert.Equal($"/{Route.Area}/{Route.Base}/{Route.SyncSegment}", Route.Sync);
        Assert.Equal($"/{Route.Area}/{Route.Base}/{Route.CalendarSegment}", Route.Calendar);
        Assert.Equal($"/{Route.Area}/{Route.Base}/{Route.TicksSegment}", Route.Ticks);
    }
}
