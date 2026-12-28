// The keys of the settings and signal blocks. Names only: every const is the exact key or value on the wire.
namespace TradePlex.Fxs.Wire;

/// <summary>The keys of the account settings block AccStg, both ways.</summary>
public static class AccountSettings
{
    /// <summary><c>EntMode</c>: The account's entry mode template. Value: a name (text) from <see cref="TradePlex.TMode"/>.</summary>
    public const string EntryMode = "EntMode";
    /// <summary><c>TRDSRC</c>: Where entries come from. Value: a name (text) from <see cref="TradePlex.TRDSRC"/>.</summary>
    public const string TradeSource = "TRDSRC";
    /// <summary><c>AvgMode</c>: The account's DCA mode template. Value: a name (text) from <see cref="TradePlex.TMode"/>.</summary>
    public const string AverageMode = "AvgMode";
    /// <summary><c>REBALMODE</c>: Rebalance: 0 off, 1 auto, 2 manual. Value: a RebalanceMode number (OFF 0, AUTO 1, MANUAL 2) from the server; the EA reads the number or the name and sends the name.</summary>
    public const string RebalanceMode = "REBALMODE";
    /// <summary><c>DAYSTOP</c>: Whether the day stop is on. Value: true or false.</summary>
    public const string DayStop = "DAYSTOP";
    /// <summary><c>DAYTP</c>: The day's target, 0 for none. Value: a number.</summary>
    public const string DayTp = "DAYTP";
    /// <summary><c>DAYSL</c>: The day's floor, 0 for none. Value: a number.</summary>
    public const string DaySl = "DAYSL";
    /// <summary><c>DCAGATE</c>: Whether the DCA gate is on. Value: true or false.</summary>
    public const string DcaGate = "DCAGATE";
    /// <summary><c>DCATGMINS</c>: The DCA gate's cool-off, in minutes. Value: a number.</summary>
    public const string DcaGateMinutes = "DCATGMINS";
    /// <summary><c>MGX</c>: The account's magic number. Value: a number.</summary>
    public const string Magic = "MGX";
    /// <summary><c>POCNT</c>: How many pending orders the EA keeps. Value: a number.</summary>
    public const string PendingCount = "POCNT";
    /// <summary><c>DCAIVMINS</c>: The least time between DCA orders, in minutes. Value: a number.</summary>
    public const string DcaIntervalMinutes = "DCAIVMINS";
    /// <summary><c>POCLSMINS</c>: When the EA cancels a pending order, in minutes. Value: a number.</summary>
    public const string PendingCloseMinutes = "POCLSMINS";
    /// <summary><c>CAPSIZE</c>: The capital the settings are sized for. Value: a number.</summary>
    public const string CapitalSize = "CAPSIZE";
    /// <summary><c>MAXDDFRC</c>: The largest drawdown, a fraction. Value: a number.</summary>
    public const string MaxDrawdownFraction = "MAXDDFRC";
    /// <summary><c>MAXDLYSECS</c>: How long an order intent stays valid, in seconds. Value: a number.</summary>
    public const string MaxDelaySeconds = "MAXDLYSECS";
    /// <summary><c>SYNCSECS</c>: The sync interval, in seconds. Value: a number.</summary>
    public const string SyncSeconds = "SYNCSECS";
    /// <summary><c>CONF</c>: Whether the EA asks before it trades. Value: true or false.</summary>
    public const string Confirm = "CONF";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        EntryMode, TradeSource, AverageMode, RebalanceMode, DayStop, DayTp, DaySl, DcaGate, DcaGateMinutes, Magic,
        PendingCount, DcaIntervalMinutes, PendingCloseMinutes, CapitalSize, MaxDrawdownFraction, MaxDelaySeconds,
        SyncSeconds, Confirm
    });
}

/// <summary>The keys of one symbol's settings in Stngs, both ways.</summary>
public static class SymbolSettings
{
    /// <summary><c>SYM</c>: The broker symbol. Value: text.</summary>
    public const string Symbol = "SYM";
    /// <summary><c>SYM6</c>: The six-letter canonical symbol. Value: text.</summary>
    public const string Symbol6 = "SYM6";
    /// <summary><c>EntMode</c>: The symbol's entry mode. Value: a name (text) from <see cref="TradePlex.TMode"/>.</summary>
    public const string EntryMode = "EntMode";
    /// <summary><c>AvgMode</c>: The symbol's DCA mode. Value: a name (text) from <see cref="TradePlex.TMode"/>.</summary>
    public const string AverageMode = "AvgMode";
    /// <summary><c>EALVL</c>: Whether the EA may DCA on its own. Value: true or false.</summary>
    public const string EaLevel = "EALVL";
    /// <summary><c>BCAN</c>: Whether the BUY side accepts orders. Value: true or false.</summary>
    public const string BuyEnabled = "BCAN";
    /// <summary><c>SCAN</c>: Whether the SELL side accepts orders. Value: true or false.</summary>
    public const string SellEnabled = "SCAN";
    /// <summary><c>USEPO</c>: Whether the ladder uses pending orders. Value: true or false.</summary>
    public const string UsePending = "USEPO";
    /// <summary><c>REBAL</c>: Whether the symbol takes part in rebalance. Value: true or false.</summary>
    public const string Rebalance = "REBAL";
    /// <summary><c>LOGEXP</c>: LOGEXP: the log-expiry setting. Value: a number.</summary>
    public const string LogExpiry = "LOGEXP";
    /// <summary><c>DCAEXP</c>: DCAEXP: the DCA-expiry setting. Value: a number.</summary>
    public const string DcaExpiry = "DCAEXP";
    /// <summary><c>USEDESC</c>: Whether DCA lots descend. Value: true or false.</summary>
    public const string UseDescent = "USEDESC";
    /// <summary><c>BELP</c>: Where a break-even SL sits past the average plus costs, a percent of price. Value: a number.</summary>
    public const string BreakEvenLockPercent = "BELP";
    /// <summary><c>BAMODE</c>: The BUY side's method (an AMode number). Value: an <see cref="TradePlex.AMode"/> number from the server; the EA reads the number or the name and sends the name.</summary>
    public const string BuyMethod = "BAMODE";
    /// <summary><c>BFXMO</c>: The BUY side's method under its old name, read when AMODE is absent. Value: an <see cref="TradePlex.AMode"/> number; the EA also reads the name (read only when BAMODE is absent).</summary>
    public const string BuyOldMethod = "BFXMO";
    /// <summary><c>BPENDING</c>: The BUY side's method waiting for the side to go flat. Value: an <see cref="TradePlex.AMode"/> number; the EA does not read it.</summary>
    public const string BuyPendingMethod = "BPENDING";
    /// <summary><c>BWAITTURN</c>: The BUY side's wait-for-the-turn switch. Value: true or false.</summary>
    public const string BuyWaitTurn = "BWAITTURN";
    /// <summary><c>BNLOT</c>: The BUY side's first lot. Value: a number.</summary>
    public const string BuyNewLot = "BNLOT";
    /// <summary><c>BTPP</c>: The BUY side's TP, a percent of price. Value: a number.</summary>
    public const string BuyTpPercent = "BTPP";
    /// <summary><c>BSLP</c>: The BUY side's SL, a percent of price (empty for none). Value: a number.</summary>
    public const string BuySlPercent = "BSLP";
    /// <summary><c>BTSP</c>: The BUY side's TS, a percent of price. Value: a number.</summary>
    public const string BuyTsPercent = "BTSP";
    /// <summary><c>BTRAIL</c>: The BUY side's trailing switch. Value: true or false.</summary>
    public const string BuyTrail = "BTRAIL";
    /// <summary><c>BHRTS</c>: The BUY side's trailing switch under its old name, read when TRAIL is absent. Value: true or false.</summary>
    public const string BuyOldTrail = "BHRTS";
    /// <summary><c>BHRSL</c>: The BUY side's hard-SL notch. Value: true or false.</summary>
    public const string BuyHardSl = "BHRSL";
    /// <summary><c>BADDCAP</c>: The BUY side's add cap. Value: a number.</summary>
    public const string BuyAddCap = "BADDCAP";
    /// <summary><c>BDYNMV</c>: The BUY side's Dynamic method's version. Value: a number.</summary>
    public const string BuyDynamicVersion = "BDYNMV";
    /// <summary><c>BFRATIO</c>: The BUY side's reward ratio (FIXD's TP is SL x ratio). Value: a number.</summary>
    public const string BuyRewardRatio = "BFRATIO";
    /// <summary><c>BRISK</c>: The BUY side's risk per trade, a percent of equity. Value: a number.</summary>
    public const string BuyRisk = "BRISK";
    /// <summary><c>BBE</c>: The BUY side's break-even switch (below EA 2.50: the break-even ticket list). Value: true or false; the EA also reads a list of ticket numbers here.</summary>
    public const string BuyBreakEven = "BBE";
    /// <summary><c>BBEP</c>: The BUY side's break-even start, a percent of price. Value: a number.</summary>
    public const string BuyBreakEvenStart = "BBEP";
    /// <summary><c>BBET</c>: The BUY side's reversal break-even ticket list. Value: a list of ticket numbers.</summary>
    public const string BuyBreakEvenTickets = "BBET";
    /// <summary><c>BGMAX</c>: The BUY side's most DCA groups. Value: a number.</summary>
    public const string BuyMaxGroups = "BGMAX";
    /// <summary><c>BLMAX</c>: The BUY side's most DCA levels in a group. Value: a number.</summary>
    public const string BuyMaxLevels = "BLMAX";
    /// <summary><c>BGMUL</c>: The BUY side's group lot multiplier. Value: a number.</summary>
    public const string BuyGroupMultiplier = "BGMUL";
    /// <summary><c>BLMUL</c>: The BUY side's level lot multiplier. Value: a number.</summary>
    public const string BuyLevelMultiplier = "BLMUL";
    /// <summary><c>BLGP</c>: The BUY side's level gap, a percent beyond the previous fill. Value: a number.</summary>
    public const string BuyLevelGap = "BLGP";
    /// <summary><c>BGGP</c>: The BUY side's group gap, a percent beyond the previous fill. Value: a number.</summary>
    public const string BuyGroupGap = "BGGP";
    /// <summary><c>BDMUL</c>: The BUY side's descent multiplier. Value: a number.</summary>
    public const string BuyDescentMultiplier = "BDMUL";
    /// <summary><c>BCATSTP</c>: The BUY side's catastrophe SL price (retired: the EA reports 0). Value: a number.</summary>
    public const string BuyCatPrice = "BCATSTP";
    /// <summary><c>BCATMNY</c>: The BUY side's catastrophe SL money loss (retired: the EA reports 0). Value: a number.</summary>
    public const string BuyCatMoney = "BCATMNY";
    /// <summary><c>BCATGEN</c>: The BUY side's catastrophe SL generation (retired: the EA reports 0). Value: a number.</summary>
    public const string BuyCatGeneration = "BCATGEN";
    /// <summary><c>SAMODE</c>: The SELL side's method (an AMode number). Value: an <see cref="TradePlex.AMode"/> number from the server; the EA reads the number or the name and sends the name.</summary>
    public const string SellMethod = "SAMODE";
    /// <summary><c>SFXMO</c>: The SELL side's method under its old name, read when AMODE is absent. Value: an <see cref="TradePlex.AMode"/> number; the EA also reads the name (read only when SAMODE is absent).</summary>
    public const string SellOldMethod = "SFXMO";
    /// <summary><c>SPENDING</c>: The SELL side's method waiting for the side to go flat. Value: an <see cref="TradePlex.AMode"/> number; the EA does not read it.</summary>
    public const string SellPendingMethod = "SPENDING";
    /// <summary><c>SWAITTURN</c>: The SELL side's wait-for-the-turn switch. Value: true or false.</summary>
    public const string SellWaitTurn = "SWAITTURN";
    /// <summary><c>SNLOT</c>: The SELL side's first lot. Value: a number.</summary>
    public const string SellNewLot = "SNLOT";
    /// <summary><c>STPP</c>: The SELL side's TP, a percent of price. Value: a number.</summary>
    public const string SellTpPercent = "STPP";
    /// <summary><c>SSLP</c>: The SELL side's SL, a percent of price (empty for none). Value: a number.</summary>
    public const string SellSlPercent = "SSLP";
    /// <summary><c>STSP</c>: The SELL side's TS, a percent of price. Value: a number.</summary>
    public const string SellTsPercent = "STSP";
    /// <summary><c>STRAIL</c>: The SELL side's trailing switch. Value: true or false.</summary>
    public const string SellTrail = "STRAIL";
    /// <summary><c>SHRTS</c>: The SELL side's trailing switch under its old name, read when TRAIL is absent. Value: true or false.</summary>
    public const string SellOldTrail = "SHRTS";
    /// <summary><c>SHRSL</c>: The SELL side's hard-SL notch. Value: true or false.</summary>
    public const string SellHardSl = "SHRSL";
    /// <summary><c>SADDCAP</c>: The SELL side's add cap. Value: a number.</summary>
    public const string SellAddCap = "SADDCAP";
    /// <summary><c>SDYNMV</c>: The SELL side's Dynamic method's version. Value: a number.</summary>
    public const string SellDynamicVersion = "SDYNMV";
    /// <summary><c>SFRATIO</c>: The SELL side's reward ratio (FIXD's TP is SL x ratio). Value: a number.</summary>
    public const string SellRewardRatio = "SFRATIO";
    /// <summary><c>SRISK</c>: The SELL side's risk per trade, a percent of equity. Value: a number.</summary>
    public const string SellRisk = "SRISK";
    /// <summary><c>SBE</c>: The SELL side's break-even switch (below EA 2.50: the break-even ticket list). Value: true or false; the EA also reads a list of ticket numbers here.</summary>
    public const string SellBreakEven = "SBE";
    /// <summary><c>SBEP</c>: The SELL side's break-even start, a percent of price. Value: a number.</summary>
    public const string SellBreakEvenStart = "SBEP";
    /// <summary><c>SBET</c>: The SELL side's reversal break-even ticket list. Value: a list of ticket numbers.</summary>
    public const string SellBreakEvenTickets = "SBET";
    /// <summary><c>SGMAX</c>: The SELL side's most DCA groups. Value: a number.</summary>
    public const string SellMaxGroups = "SGMAX";
    /// <summary><c>SLMAX</c>: The SELL side's most DCA levels in a group. Value: a number.</summary>
    public const string SellMaxLevels = "SLMAX";
    /// <summary><c>SGMUL</c>: The SELL side's group lot multiplier. Value: a number.</summary>
    public const string SellGroupMultiplier = "SGMUL";
    /// <summary><c>SLMUL</c>: The SELL side's level lot multiplier. Value: a number.</summary>
    public const string SellLevelMultiplier = "SLMUL";
    /// <summary><c>SLGP</c>: The SELL side's level gap, a percent beyond the previous fill. Value: a number.</summary>
    public const string SellLevelGap = "SLGP";
    /// <summary><c>SGGP</c>: The SELL side's group gap, a percent beyond the previous fill. Value: a number.</summary>
    public const string SellGroupGap = "SGGP";
    /// <summary><c>SDMUL</c>: The SELL side's descent multiplier. Value: a number.</summary>
    public const string SellDescentMultiplier = "SDMUL";
    /// <summary><c>SCATSTP</c>: The SELL side's catastrophe SL price (retired: the EA reports 0). Value: a number.</summary>
    public const string SellCatPrice = "SCATSTP";
    /// <summary><c>SCATMNY</c>: The SELL side's catastrophe SL money loss (retired: the EA reports 0). Value: a number.</summary>
    public const string SellCatMoney = "SCATMNY";
    /// <summary><c>SCATGEN</c>: The SELL side's catastrophe SL generation (retired: the EA reports 0). Value: a number.</summary>
    public const string SellCatGeneration = "SCATGEN";
    /// <summary><c>T646B</c>: The BUY side's SL rollout mark (T646). Value: true or false.</summary>
    public const string BuyRolloutMark = "T646B";
    /// <summary><c>T646S</c>: The SELL side's SL rollout mark (T646). Value: true or false.</summary>
    public const string SellRolloutMark = "T646S";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Symbol, Symbol6, EntryMode, AverageMode, EaLevel, BuyEnabled, SellEnabled, UsePending, Rebalance, LogExpiry,
        DcaExpiry, UseDescent, BreakEvenLockPercent, BuyMethod, BuyOldMethod, BuyPendingMethod, BuyWaitTurn, BuyNewLot,
        BuyTpPercent, BuySlPercent, BuyTsPercent, BuyTrail, BuyOldTrail, BuyHardSl, BuyAddCap, BuyDynamicVersion,
        BuyRewardRatio, BuyRisk, BuyBreakEven, BuyBreakEvenStart, BuyBreakEvenTickets, BuyMaxGroups, BuyMaxLevels,
        BuyGroupMultiplier, BuyLevelMultiplier, BuyLevelGap, BuyGroupGap, BuyDescentMultiplier, BuyCatPrice,
        BuyCatMoney, BuyCatGeneration, SellMethod, SellOldMethod, SellPendingMethod, SellWaitTurn, SellNewLot,
        SellTpPercent, SellSlPercent, SellTsPercent, SellTrail, SellOldTrail, SellHardSl, SellAddCap,
        SellDynamicVersion, SellRewardRatio, SellRisk, SellBreakEven, SellBreakEvenStart, SellBreakEvenTickets,
        SellMaxGroups, SellMaxLevels, SellGroupMultiplier, SellLevelMultiplier, SellLevelGap, SellGroupGap,
        SellDescentMultiplier, SellCatPrice, SellCatMoney, SellCatGeneration, BuyRolloutMark, SellRolloutMark
    });
}

/// <summary>The keys of one side in the Fin block (Fin, then symbol, then Buy or Sell).</summary>
public static class FinSide
{
    /// <summary><c>B</c>: The BUY side's object. Value: an object (keys: FinSide).</summary>
    public const string Buy = "B";
    /// <summary><c>S</c>: The SELL side's object. Value: an object (keys: FinSide).</summary>
    public const string Sell = "S";
    /// <summary><c>SigMin</c>: The least signal band an entry needs. Value: a band name (text).</summary>
    public const string SignalMinimum = "SigMin";
    /// <summary><c>TrdMin</c>: The least trend band an entry needs. Value: a band name (text).</summary>
    public const string TrendMinimum = "TrdMin";
    /// <summary><c>ConfMin</c>: The least confidence band an entry needs. Value: a band name (text).</summary>
    public const string ConfidenceMinimum = "ConfMin";
    /// <summary><c>FinSig</c>: The current signal band. Value: a band name (text).</summary>
    public const string Signal = "FinSig";
    /// <summary><c>FinTrd</c>: The current trend band. Value: a band name (text).</summary>
    public const string Trend = "FinTrd";
    /// <summary><c>FinConf</c>: The current confidence band. Value: a band name (text).</summary>
    public const string Confidence = "FinConf";
    /// <summary><c>GateOn</c>: Whether the DCA gate is on for this side. Value: true or false.</summary>
    public const string GateOn = "GateOn";
    /// <summary><c>SigVer</c>: The side's signal version (the DCA latch). Value: a number.</summary>
    public const string SignalVersion = "SigVer";
    /// <summary><c>FinScore</c>: The score behind the signal, for display only. Value: a number.</summary>
    public const string Score = "FinScore";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Buy, Sell, SignalMinimum, TrendMinimum, ConfidenceMinimum, Signal, Trend, Confidence, GateOn, SignalVersion,
        Score
    });
}

/// <summary>The keys of the FinStg block.</summary>
public static class FinSettings
{
    /// <summary><c>StratName</c>: The strategy's name. Value: text.</summary>
    public const string StrategyName = "StratName";
    /// <summary><c>ISNO</c>: The strategy's number. Value: a number.</summary>
    public const string StrategyNumber = "ISNO";
    /// <summary><c>RiskLev</c>: The strategy's risk level. Value: a name (text).</summary>
    public const string RiskLevel = "RiskLev";
    /// <summary><c>SigMode</c>: The strategy's signal mode. Value: a name (text).</summary>
    public const string SignalMode = "SigMode";
    /// <summary><c>GateOn</c>: Whether the strategy's DCA gate is on. Value: true or false.</summary>
    public const string GateOn = "GateOn";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        StrategyName, StrategyNumber, RiskLevel, SignalMode, GateOn
    });
}
