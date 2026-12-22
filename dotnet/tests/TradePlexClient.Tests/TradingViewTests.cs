using Xunit;

namespace TradePlex.Tests;

/// <summary>The TradingView alert reader, key rules and per-bot limits. These are TradePlex's TP618 cases, moved here with
/// the code in 0.27.0, so every consumer (TradePlex and FinQuest) relies on one tested reader.</summary>
public sealed class TradingViewTests
{
    private static readonly DateTime Now = new(2026, 12, 22, 4, 0, 0, DateTimeKind.Utc);
    private const string Lines = "TVSIG v1\nsymbol: XAUUSD\nside: buy\nentry: 2600\nsl: 2574\ntp1: 2652";

    private static TradingViewSignalRead Read(string text, string legacyUnits = "Pips") =>
        TradingViewSignalReader.Read(text, Now, legacyStopUnits: legacyUnits);

    private static void Refused(TradingViewSignalRead read, string? reason = null)
    {
        Assert.Equal(TradingViewSignalReader.KindNotRead, read.Kind);
        Assert.False(string.IsNullOrWhiteSpace(read.Reason));
        if (reason is not null) Assert.Equal(reason, read.Reason);
    }

    // --- The three formats ---

    [Theory]
    [InlineData(Lines)]
    [InlineData("{\"symbol\":\"XAUUSD\",\"side\":\"buy\",\"entry\":2600,\"sl\":2574,\"tp1\":2652}")]
    [InlineData("ignored,buy,XAUUSD,sl_price=2574,tp_price=2652,risk=1")]
    public void AllThreeFormatsReadTheSameBuy(string text)
    {
        var read = Read(text);
        Assert.Equal(TradingViewSignalReader.KindSignal, read.Kind);
        Assert.Equal("BUY", read.Side);
        Assert.Equal("XAUUSD", read.Symbol);
        Assert.Equal(["XAUUSD"], read.SymbolCandidates);
        Assert.Equal(TradingViewSignalReader.ModeMarket, read.Mode);
        Assert.Equal(2574m, read.SL);
        Assert.Equal([2652m], read.TPs);
        Assert.Equal("Price", read.SlUnits);
        Assert.Equal("Price", read.TpUnits);
        Assert.Equal(text, read.Text);
        Assert.Equal(Now, read.DateUtc);
    }

    [Fact]
    public void SellIsItsOwnSide()
    {
        var read = Read("licence,sell,EURUSD,sl=1.2,tp=1.0");
        Assert.Equal(TradingViewSignalReader.KindSignal, read.Kind);
        Assert.Equal("SELL", read.Side);
    }

    [Theory]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\ntp: 2652")]
    [InlineData("{\"symbol\":\"XAUUSD\",\"side\":\"buy\",\"tp\":2652}")]
    [InlineData("ignored,buy,XAUUSD,tp=2652")]
    public void AMissingSlIsReadForTheRouteToDecide(string text)
    {
        var read = Read(text);
        Assert.Equal(TradingViewSignalReader.KindSignal, read.Kind);
        Assert.Null(read.SL);
    }

    [Theory]
    [InlineData("closelong", "BUY")]
    [InlineData("closeshort", "SELL")]
    [InlineData("closelongshort", "")]
    public void ClosesAreReadInPineAndTvsig(string command, string side)
    {
        var pine = Read("ignored," + command + ",XAUUSD");
        Assert.Equal(TradingViewSignalReader.KindClose, pine.Kind);
        Assert.Equal(side, pine.Side);
        Assert.Equal(TradingViewSignalReader.KindClose, Read("TVSIG v1\nsymbol: XAUUSD\naction: " + command).Kind);
    }

    [Theory]
    [InlineData("")]
    [InlineData("hello")]
    [InlineData("{}")]
    [InlineData("{broken")]
    [InlineData("{\"symbol\":[],\"side\":\"buy\"}")]
    [InlineData("TVSIG v1\nsymbol XAUUSD")]
    [InlineData("ignored,hedge,XAUUSD")]
    [InlineData("ignored,buy,XAUUSD,sl=pips")]
    [InlineData("ignored,buy,XAUUSD,sl=2574,sl=2570")]
    [InlineData("TVSIG v1\nsymbol: EURUSD\nside: buy\nmode: limit")]
    [InlineData("TVSIG v1\nsymbol: EURUSD\nside: buy\ntime: yesterday")]
    [InlineData("TVSIG v1\nsymbol: EURUSD\nside: buy\nentry: 1.1\nsl: 1.2\ntp: 1.3")]
    [InlineData("{\"symbol\":\"XAUUSD\",\"symbol\":\"EURUSD\",\"side\":\"buy\"}")]
    [InlineData("{\"format\":\"TVSIG v2\",\"symbol\":\"XAUUSD\",\"side\":\"buy\"}")]
    public void AMalformedAlertNamesItsRefusal(string text) => Refused(Read(text));

    // --- The SL and TP level rule ---

    [Theory]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\nsl: 2652\ntp: 2574")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: sell\nsl: 2574\ntp: 2652")]
    [InlineData("{\"symbol\":\"XAUUSD\",\"side\":\"buy\",\"sl\":2652,\"tp\":2574}")]
    [InlineData("ignored,buy,XAUUSD,sl_price=2652,tp_price=2574")]
    [InlineData("ignored,sell,XAUUSD,sl_price=2574,tp_price=2652")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\nsl: 2574\ntp1: 2652\ntp2: 2560")]
    public void AMarketAlertWithNoEntryChecksItsTpsAgainstTheSl(string text) =>
        Refused(Read(text), "The SL or TP is on the wrong side of the entry.");

    [Theory]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\nsl: 2574\ntp: 2652", "BUY")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: sell\nsl: 2652\ntp: 2574", "SELL")]
    public void AMarketAlertWithNoEntryAndSoundLevelsIsRead(string text, string side)
    {
        var read = Read(text);
        Assert.Equal(TradingViewSignalReader.KindSignal, read.Kind);
        Assert.Equal(side, read.Side);
        Assert.Null(read.EntryFrom);
    }

    [Theory]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\nentry: 2600\nsl: 2610\ntp: 2652")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\nentry: 2600\nsl: 2574\ntp: 2590")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\nentry: 2600\nsl: 2574\ntp1: 2652\ntp2: 2590")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: sell\nentry: 2600\nsl: 2590\ntp: 2574")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: sell\nentry: 2600\nsl: 2626\ntp: 2610")]
    public void WithAnEntryTheSlAndEveryTpAreCheckedAgainstIt(string text) => Refused(Read(text));

    [Fact]
    public void WithAnEntrySoundLevelsAreRead()
    {
        Assert.Equal(TradingViewSignalReader.KindSignal, Read(Lines).Kind);
        var sell = Read("TVSIG v1\nsymbol: XAUUSD\nside: sell\nmode: limit\nentry: 2600\nsl: 2626\ntp1: 2574\ntp2: 2550");
        Assert.Equal(TradingViewSignalReader.KindSignal, sell.Kind);
        Assert.Equal(TradingViewSignalReader.ModeLimit, sell.Mode);
        Assert.Equal(2600m, sell.EntryFrom);
        Assert.Equal([2574m, 2550m], sell.TPs);
    }

    [Fact]
    public void DistancesAreNotPricesSoTheLevelRuleWaitsForTheBrokerPrice()
    {
        Assert.Equal(TradingViewSignalReader.KindSignal, Read("licence,buy,XAUUSD,sl=2652,tp=2574", "Pips").Kind);
        Refused(Read("licence,buy,XAUUSD,sl=2652,tp=2574", "Price"));
    }

    // --- Sizes ---

    [Fact]
    public void PineRiskIsTheAlertQuantityWithoutEchoingItsValue()
    {
        var read = Read("ignored,buy,XAUUSD,sl_price=2574,tp_price=2652,risk=1");
        Assert.Equal(TradingViewSignalReader.SizeQuantity, read.SizeKind);
        Assert.Equal("risk", read.SizeKey);
        Assert.Equal(1m, read.Size);
        Assert.DoesNotContain("risk=1", read.Note);
    }

    [Theory]
    [InlineData("licence,buy,EURUSD,vol_lots=0.3", "QUANTITY", "vol_lots", "0.3")]
    [InlineData("TVSIG v1\nsymbol: EURUSD\nside: buy\nlot: 0.5", "QUANTITY", "lot", "0.5")]
    [InlineData("{\"symbol\":\"EURUSD\",\"side\":\"buy\",\"volume\":2}", "QUANTITY", "volume", "2")]
    [InlineData("licence,buy,EURUSD,vol_dollar=25", "MONEY", "vol_dollar", "25")]
    [InlineData("licence,buy,EURUSD,amount=40", "MONEY", "amount", "40")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\namount: 25", "MONEY", "amount", "25")]
    [InlineData("{\"symbol\":\"XAUUSD\",\"side\":\"buy\",\"cash\":\"12.5\"}", "MONEY", "cash", "12.5")]
    public void TheReadNamesTheSizeAndTheKeyItCameFrom(string text, string kind, string key, string size)
    {
        var read = Read(text);
        Assert.Equal(TradingViewSignalReader.KindSignal, read.Kind);
        Assert.Equal(kind, read.SizeKind);
        Assert.Equal(key, read.SizeKey);
        Assert.Equal(decimal.Parse(size, System.Globalization.CultureInfo.InvariantCulture), read.Size);
        Assert.DoesNotContain(key, read.Note);
    }

    [Fact]
    public void NoSizeIsNone()
    {
        var read = Read(Lines);
        Assert.Equal(TradingViewSignalReader.SizeNone, read.SizeKind);
        Assert.Equal("", read.SizeKey);
        Assert.Null(read.Size);
    }

    [Theory]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\nlot: 1\namount: 25")]
    [InlineData("{\"symbol\":\"XAUUSD\",\"side\":\"buy\",\"volume\":1,\"cash\":25}")]
    [InlineData("licence,buy,EURUSD,risk=1,vol_dollar=25")]
    [InlineData("licence,buy,EURUSD,risk=SECRET,vol_lots=SECRET")]
    public void TwoSizeFieldsRefuseTheWholeAlert(string text)
    {
        var read = Read(text);
        Refused(read, "Use only one alert size field.");
        Assert.DoesNotContain("SECRET", read.Reason);
    }

    [Theory]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\namount: 0")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\namount: abc")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\namount: -1")]
    [InlineData("TVSIG v1\nsymbol: XAUUSD\nside: buy\namount: ")]
    [InlineData("{\"symbol\":\"XAUUSD\",\"side\":\"buy\",\"cash\":0}")]
    [InlineData("licence,buy,EURUSD,risk=")]
    [InlineData("licence,buy,EURUSD,risk=0")]
    [InlineData("licence,buy,EURUSD,risk=-1")]
    [InlineData("licence,buy,EURUSD,risk=SECRET")]
    [InlineData("licence,buy,EURUSD,vol_dollar=0")]
    public void ASizeThatIsNotAPositiveNumberRefusesTheWholeAlertWithNoFallback(string text)
    {
        var read = Read(text);
        Refused(read);
        Assert.DoesNotContain("SECRET", read.Reason);
    }

    [Theory]
    [InlineData("vol_pct_bal_loss")]
    [InlineData("vol_pct_eq_loss")]
    [InlineData("vol_pct_bal_margin")]
    public void PercentSizingIsNotUsedAndNamedWithoutItsValue(string key)
    {
        var read = Read("licence,buy,EURUSD," + key + "=SECRET");
        Assert.Equal(TradingViewSignalReader.KindSignal, read.Kind);
        Assert.Equal(TradingViewSignalReader.SizeNone, read.SizeKind);
        Assert.Equal("Not used: " + key + ". Percent sizing is not used; the bot's own size settings apply.", read.Note);
        Assert.DoesNotContain("SECRET", read.Note);
    }

    [Fact]
    public void PineOnlySyntaxDoesNotBecomeATvsigField()
    {
        var read = Read("TVSIG v1\nsymbol: EURUSD\nside: buy\nrisk: 1");
        Assert.Contains("Unsupported options: risk", read.Note);
        Assert.Equal(TradingViewSignalReader.SizeNone, read.SizeKind);
    }

    [Fact]
    public void AMoneySizeKeepsTheOtherNotes()
    {
        var read = Read("TVSIG v1\nsymbol: XAUUSD\nside: buy\namount: 25\nleverage: 5");
        Assert.Equal(TradingViewSignalReader.KindSignal, read.Kind);
        Assert.Equal((TradingViewSignalReader.SizeMoney, "amount"), (read.SizeKind, read.SizeKey));
        Assert.Equal("Unsupported options: leverage.", read.Note);
        var pine = Read("licence,buy,EURUSD,vol_dollar=25,vol_pct_eq_loss=2");
        Assert.Equal((TradingViewSignalReader.SizeMoney, "vol_dollar"), (pine.SizeKind, pine.SizeKey));
        Assert.StartsWith("Not used: vol_pct_eq_loss.", pine.Note);
    }

    // --- Options, units and what reasons may show ---

    [Theory]
    [InlineData("traildist=10")]
    [InlineData("betrigger=10")]
    [InlineData("sl_atr=2")]
    [InlineData("sl_pips=20,sl_pct=1")]
    [InlineData("unknown_volume=2")]
    public void AnUnsupportedStopOrSizingOptionRefusesTheAlert(string option) => Refused(Read("licence,buy,EURUSD," + option));

    [Theory]
    [InlineData("licence,SECRET,EURUSD")]
    [InlineData("{\"SECRET\":[]}")]
    [InlineData("licence,buy,EURUSD,secret=VALUE,a=1,b=2,c=3,d=4,e=5,f=6")]
    [InlineData("licence,buy,EURUSD,<script>=SECRET")]
    public void NoAlertTextOrOptionValueReachesAReasonOrNote(string text)
    {
        var read = Read(text);
        Assert.DoesNotContain("SECRET", read.Reason);
        Assert.DoesNotContain("VALUE", read.Note);
        Assert.DoesNotContain("<script>", read.Note);
    }

    [Fact]
    public void OptionNamesAreBoundedToFiveSafeNames() =>
        Assert.Equal("Unsupported options: a, b, c, d, e.", Read("licence,buy,EURUSD,a=1,b=2,c=3,d=4,e=5,f=6").Note);

    [Theory]
    [InlineData("Pips", "1.098", "1.104")]
    [InlineData("Price", "20", "40")]
    [InlineData("Percent", "0.88", "1.54")]
    public void PineLegacyUnitsComeFromTheSource(string units, string sl, string tp)
    {
        var read = Read("licence,buy,EURUSD,sl=20,tp=40", units);
        Assert.Equal(TradingViewSignalReader.KindSignal, read.Kind);
        Assert.Equal((units, units), (read.SlUnits, read.TpUnits));
        Assert.Equal(decimal.Parse(sl, System.Globalization.CultureInfo.InvariantCulture), TradingViewRules.StopPrice(read.SL!.Value, units, 1.1m, .00001m, true, true));
        Assert.Equal(decimal.Parse(tp, System.Globalization.CultureInfo.InvariantCulture), TradingViewRules.StopPrice(read.TPs.Single(), units, 1.1m, .00001m, true, false));
    }

    [Theory]
    [InlineData("pips", "Pips")]
    [InlineData("price", "Price")]
    [InlineData("pct", "Percent")]
    public void ExplicitUnitsOverrideTheSourceSetting(string suffix, string units)
    {
        var read = Read($"licence,buy,EURUSD,sl_{suffix}=20,tp_{suffix}=40", "Price");
        Assert.Equal(TradingViewSignalReader.KindSignal, read.Kind);
        Assert.Equal((units, units), (read.SlUnits, read.TpUnits));
    }

    [Fact]
    public void StopPriceConvertsDistancesAndRefusesWhatItCannot()
    {
        Assert.Equal(1.102m, TradingViewRules.StopPrice(20, "Pips", 1.1m, .00001m, false, true));
        Assert.Equal(2598m, TradingViewRules.StopPrice(20, "Pips", 2600m, .01m, true, true));
        Assert.Equal(7m, TradingViewRules.StopPrice(7, "Price", 0, null, true, true));
        Assert.Throws<InvalidOperationException>(() => TradingViewRules.StopPrice(20, "Pips", 0, .01m, true, true));
        Assert.Throws<InvalidOperationException>(() => TradingViewRules.StopPrice(20, "Pips", 1.1m, null, true, true));
        Assert.Throws<InvalidOperationException>(() => TradingViewRules.StopPrice(200, "Percent", 1.1m, null, true, true));
        Assert.Equal("Percent", TradingViewRules.LegacyUnits("Percent"));
        Assert.Throws<InvalidOperationException>(() => TradingViewRules.LegacyUnits("Points"));
    }

    [Fact]
    public void PriceDistancesNameTheSlAndEachTp()
    {
        Assert.Equal(" Alert price distances from the entry: SL 26, TP1 52, TP2 100.5.", TradingViewRules.PriceDistances(2600m, 2574m, [2652m, 2700.5m]));
        Assert.Equal("", TradingViewRules.PriceDistances(2600m, null, []));
    }

    [Fact]
    public void AlertTimesAreReadAndAgeBelongsToEachRoute()
    {
        var sent = Now.AddSeconds(-61);
        var unix = Read("TVSIG v1\nsymbol: XAUUSD\nside: buy\ntime: " + new DateTimeOffset(sent).ToUnixTimeSeconds());
        Assert.Equal(sent, unix.DateUtc);
        Assert.True(TradingViewRules.TooOld(unix.DateUtc, Now, 60));
        Assert.False(TradingViewRules.TooOld(unix.DateUtc, Now, 120));
        Assert.Equal(sent, Read("TVSIG v1\nsymbol: XAUUSD\nside: buy\ntime: " + new DateTimeOffset(sent).ToUnixTimeMilliseconds()).DateUtc);
        Assert.Equal(sent, Read("TVSIG v1\nsymbol: XAUUSD\nside: buy\ntime: 2026-12-22T03:58:59Z").DateUtc);
        Assert.True(TradingViewRules.TooOld(Now.AddSeconds(-2), Now, 0));
        Assert.False(TradingViewRules.TooOld(Now.AddHours(-23), Now, 999_999));
        Assert.True(TradingViewRules.TooOld(Now.AddHours(-25), Now, 999_999));
    }

    // --- Keys and senders ---

    [Fact]
    public void KeysAreUrlSafe256BitAndHashedOneWay()
    {
        var key = TradingViewRules.NewKey();
        var other = TradingViewRules.NewKey();
        Assert.True(TradingViewRules.KeyShape(key));
        Assert.Equal(47, key.Length);
        Assert.StartsWith("tvs_", key);
        Assert.NotEqual(key, other);
        Assert.Matches("^[0-9a-f]{64}$", TradingViewRules.Hash(key));
        Assert.NotEqual(TradingViewRules.Hash(key), TradingViewRules.Hash(other));
        // Stored key hashes were written as lower-case SHA-256 hex; the rewrite must keep giving the same strings.
        Assert.Equal("ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad", TradingViewRules.Hash("abc"));
        Assert.Equal("e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855", TradingViewRules.Hash(""));
    }

    [Fact]
    public void KeyShapeRefusesAnythingElse()
    {
        var body = new string('a', 43);
        Assert.True(TradingViewRules.KeyShape("tvs_" + body));
        Assert.True(TradingViewRules.KeyShape("tvs_" + new string('Z', 41) + "-_"));
        Assert.False(TradingViewRules.KeyShape("tvs_" + body.Substring(1)));
        Assert.False(TradingViewRules.KeyShape("tvs_" + body + "a"));
        Assert.False(TradingViewRules.KeyShape("tvx_" + body));
        Assert.False(TradingViewRules.KeyShape("TVS_" + body));
        Assert.False(TradingViewRules.KeyShape("tvs_" + body.Substring(1) + "="));
        Assert.False(TradingViewRules.KeyShape("tvs_" + body.Substring(1) + "+"));
        Assert.False(TradingViewRules.KeyShape("unknown"));
    }

    [Fact]
    public void TheSenderListAndLimitsAreTradingViews()
    {
        Assert.Equal(4, TradingViewRules.SenderAddresses.Length);
        Assert.All(TradingViewRules.SenderAddresses, ip => Assert.True(TradingViewRules.TradingViewIp(ip)));
        Assert.False(TradingViewRules.TradingViewIp("127.0.0.1"));
        Assert.Equal(4096, TradingViewRules.MaxBodyBytes);
        Assert.Equal(60, TradingViewRules.PerMinute);
        Assert.Equal(20, TradingViewRules.MaxSources);
        Assert.Equal("TradingView", TradingViewRules.Source);
    }

    [Fact]
    public void OwnTradeNeedsTheRouteAccountAndSymbol()
    {
        Assert.True(TradingViewRules.OwnTrade("first", "first", 1, 1, "XAUUSD", "xauusd"));
        Assert.False(TradingViewRules.OwnTrade("", "", 1, 1, "XAUUSD", "XAUUSD"));
        Assert.False(TradingViewRules.OwnTrade("first", "other", 1, 1, "XAUUSD", "XAUUSD"));
        Assert.False(TradingViewRules.OwnTrade("first", "first", 1, 2, "XAUUSD", "XAUUSD"));
        Assert.False(TradingViewRules.OwnTrade("first", "first", 1, 1, "XAUUSD", "EURUSD"));
    }

    // --- Per-bot limits ---

    public static TheoryData<decimal?, decimal?, decimal> StartingLots => new()
    {
        { .25m, .1m, 2.5m }, { 0m, .2m, 2m }, { null, null, 1m }, { 0m, 0m, 1m }, { .0125m, 1m, .13m }, { .0001m, null, .01m }
    };

    [Theory]
    [MemberData(nameof(StartingLots))]
    public void StartingLotIsTenTimesTheBotOrAccountLot(decimal? botLot, decimal? normalLot, decimal expected) =>
        Assert.Equal(expected, TradingViewBotLimits.StartingLot(botLot, normalLot));

    [Fact]
    public void ValidationRefusesBadCapsAndAcceptsTheBoundaries()
    {
        Assert.Equal(20, TradingViewBotLimits.StartingTradesPerHour);
        foreach (var lot in new[] { 0m, -1m, .001m, 1.001m })
            Assert.StartsWith("Largest lot", TradingViewBotLimits.Validation(lot, 20));
        foreach (var count in new[] { 0, -1, 501 })
            Assert.StartsWith("Most trades", TradingViewBotLimits.Validation(1m, count));
        Assert.Null(TradingViewBotLimits.Validation(.01m, 1));
        Assert.Null(TradingViewBotLimits.Validation(2.5m, 500));
    }

    [Fact]
    public void LotRefusalNamesBothLots()
    {
        Assert.Equal("This alert would open 2.50 lots; this bot allows at most 1.00 per alert.", TradingViewBotLimits.LotRefusal(2.5m, 1m));
        Assert.Null(TradingViewBotLimits.LotRefusal(1m, 1m));
    }

    [Fact]
    public void HourRefusalCountsWhatIsOpenAndWhatTheAlertWouldOpen()
    {
        Assert.Equal("This bot has opened 20 trades in the last hour, its limit.", TradingViewBotLimits.HourRefusal(20, 1, 20));
        Assert.Equal("This alert would open 2 trades; this bot has opened 19 in the last hour and allows at most 20.", TradingViewBotLimits.HourRefusal(19, 2, 20));
        Assert.Null(TradingViewBotLimits.HourRefusal(19, 1, 20));
        Assert.Null(TradingViewBotLimits.HourRefusal(0, 0, 1));
    }
}
