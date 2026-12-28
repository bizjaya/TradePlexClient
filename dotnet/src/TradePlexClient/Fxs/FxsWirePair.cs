// The keys of a symbol's specification and quote. Names only: every const is the exact key or value on the wire.
namespace TradePlex.Fxs.Wire;

/// <summary>The keys of one symbol's broker specification in PAIRS.</summary>
public static class Pair
{
    /// <summary><c>SYM</c>: The broker symbol. Value: text.</summary>
    public const string Symbol = "SYM";
    /// <summary><c>MD5</c>: The row's hash. Value: text.</summary>
    public const string Hash = "MD5";
    /// <summary><c>BID</c>: The bid. Value: a number.</summary>
    public const string Bid = "BID";
    /// <summary><c>ASK</c>: The ask. Value: a number.</summary>
    public const string Ask = "ASK";
    /// <summary><c>QTM</c>: The quote's time (broker epoch seconds). Value: a number.</summary>
    public const string QuoteTime = "QTM";
    /// <summary><c>TV</c>: The tick value. Value: a number.</summary>
    public const string TickValue = "TV";
    /// <summary><c>TS</c>: The tick size. Value: a number.</summary>
    public const string TickSize = "TS";
    /// <summary><c>TV_PROFIT</c>: The tick value for a profit. Value: a number.</summary>
    public const string TickValueProfit = "TV_PROFIT";
    /// <summary><c>TV_LOSS</c>: The tick value for a loss. Value: a number.</summary>
    public const string TickValueLoss = "TV_LOSS";
    /// <summary><c>PT</c>: The point size. Value: a number.</summary>
    public const string Point = "PT";
    /// <summary><c>DIGITS</c>: The price digits. Value: a number.</summary>
    public const string Digits = "DIGITS";
    /// <summary><c>SPREAD</c>: The spread, in points. Value: a number.</summary>
    public const string Spread = "SPREAD";
    /// <summary><c>MINLOT</c>: The smallest lot. Value: a number.</summary>
    public const string MinLot = "MINLOT";
    /// <summary><c>MAXLOT</c>: The largest lot. Value: a number.</summary>
    public const string MaxLot = "MAXLOT";
    /// <summary><c>LOTSTEP</c>: The lot step. Value: a number.</summary>
    public const string LotStep = "LOTSTEP";
    /// <summary><c>STOPLVL</c>: The broker's stop level, in points. Value: a number.</summary>
    public const string StopLevel = "STOPLVL";
    /// <summary><c>FREEZLVL</c>: The broker's freeze level, in points. Value: a number.</summary>
    public const string FreezeLevel = "FREEZLVL";
    /// <summary><c>CONTRACT_SIZE</c>: The contract size. Value: a number.</summary>
    public const string ContractSize = "CONTRACT_SIZE";
    /// <summary><c>CURRENCY_BASE</c>: The base currency. Value: text.</summary>
    public const string BaseCurrency = "CURRENCY_BASE";
    /// <summary><c>CURRENCY_PROFIT</c>: The profit currency. Value: text.</summary>
    public const string ProfitCurrency = "CURRENCY_PROFIT";
    /// <summary><c>CALC_MODE</c>: The broker's profit calculation mode. Value: a name (text).</summary>
    public const string CalcMode = "CALC_MODE";
    /// <summary><c>TRADE_MODE</c>: The broker's trade mode. Value: a name (text).</summary>
    public const string TradeMode = "TRADE_MODE";
    /// <summary><c>SWAP_TYPE</c>: The swap type. Value: a name (text).</summary>
    public const string SwapType = "SWAP_TYPE";
    /// <summary><c>SWAP_LONG</c>: The long swap. Value: a number.</summary>
    public const string SwapLong = "SWAP_LONG";
    /// <summary><c>SWAP_SHORT</c>: The short swap. Value: a number.</summary>
    public const string SwapShort = "SWAP_SHORT";
    /// <summary><c>MARGIN_MODE</c>: The symbol's margin mode. Value: a name (text).</summary>
    public const string MarginMode = "MARGIN_MODE";
    /// <summary><c>MARGIN_INIT</c>: The initial margin. Value: a number.</summary>
    public const string MarginInitial = "MARGIN_INIT";
    /// <summary><c>MARGIN_MAINT</c>: The maintenance margin. Value: a number.</summary>
    public const string MarginMaintenance = "MARGIN_MAINT";
    /// <summary><c>MARGIN_1LOT</c>: The margin of one lot. Value: a number.</summary>
    public const string MarginOneLot = "MARGIN_1LOT";
    /// <summary><c>MARGIN_1LOT_PRC</c>: The price MARGIN_1LOT was taken at. Value: a number.</summary>
    public const string MarginOneLotPrice = "MARGIN_1LOT_PRC";
    /// <summary><c>MARGIN_1LOT_P2</c>: A second margin of one lot. Value: a number.</summary>
    public const string MarginOneLotSecond = "MARGIN_1LOT_P2";
    /// <summary><c>MARGIN_1LOT_P2_PRC</c>: The price MARGIN_1LOT_P2 was taken at. Value: a number.</summary>
    public const string MarginOneLotSecondPrice = "MARGIN_1LOT_P2_PRC";
    /// <summary><c>COMM_1LOT</c>: The commission of one lot. Value: a number.</summary>
    public const string CommissionOneLot = "COMM_1LOT";
    /// <summary><c>VOLUME_LIMIT</c>: The broker's volume limit. Value: a number.</summary>
    public const string VolumeLimit = "VOLUME_LIMIT";
    /// <summary><c>MARGIN_HEDGE</c>: The hedged margin. Value: a number.</summary>
    public const string MarginHedged = "MARGIN_HEDGE";
    /// <summary><c>MARGIN_HEDGE_USE_LEG</c>: Whether hedged margin uses the larger leg. Value: true or false.</summary>
    public const string MarginHedgeUseLeg = "MARGIN_HEDGE_USE_LEG";
    /// <summary><c>MARGMODE</c>: The account's margin mode. Value: a name (text).</summary>
    public const string AccountMarginMode = "MARGMODE";
    /// <summary><c>ACCTHEDGE</c>: Whether the account hedges. Value: true or false.</summary>
    public const string AccountHedging = "ACCTHEDGE";
    /// <summary><c>ACCTFIFO</c>: Whether the account closes first-in first-out. Value: true or false.</summary>
    public const string AccountFifo = "ACCTFIFO";
    /// <summary><c>MARGIN_CCY</c>: The account's margin currency. Value: text.</summary>
    public const string MarginCurrency = "MARGIN_CCY";
    /// <summary><c>PROFIT_MODE</c>: The broker's profit mode. Value: a name (text).</summary>
    public const string ProfitMode = "PROFIT_MODE";
    /// <summary><c>MARGIN_PCT</c>: The margin percent (always 0 today). Value: a number.</summary>
    public const string MarginPercent = "MARGIN_PCT";
    /// <summary><c>ORDER_MODE</c>: The order types the broker allows. Value: a number, or empty text when the broker does not say.</summary>
    public const string OrderMode = "ORDER_MODE";
    /// <summary><c>FILLING_MODE</c>: The filling modes the broker allows. Value: a number, or empty text when the broker does not say.</summary>
    public const string FillingMode = "FILLING_MODE";
    /// <summary><c>EXPIRATION_MODE</c>: The expiration modes the broker allows. Value: a number, or empty text when the broker does not say.</summary>
    public const string ExpirationMode = "EXPIRATION_MODE";
    /// <summary><c>EXEC_MODE</c>: The execution mode. Value: a name (text).</summary>
    public const string ExecutionMode = "EXEC_MODE";
    /// <summary><c>GTC_MODE</c>: How good-till-cancelled orders behave. Value: a name (text).</summary>
    public const string GtcMode = "GTC_MODE";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Symbol, Hash, Bid, Ask, QuoteTime, TickValue, TickSize, TickValueProfit, TickValueLoss, Point, Digits, Spread,
        MinLot, MaxLot, LotStep, StopLevel, FreezeLevel, ContractSize, BaseCurrency, ProfitCurrency, CalcMode,
        TradeMode, SwapType, SwapLong, SwapShort, MarginMode, MarginInitial, MarginMaintenance, MarginOneLot,
        MarginOneLotPrice, MarginOneLotSecond, MarginOneLotSecondPrice, CommissionOneLot, VolumeLimit, MarginHedged,
        MarginHedgeUseLeg, AccountMarginMode, AccountHedging, AccountFifo, MarginCurrency, ProfitMode, MarginPercent,
        OrderMode, FillingMode, ExpirationMode, ExecutionMode, GtcMode
    });
}

/// <summary>The keys of one symbol's quote in QUOTES.</summary>
public static class Quote
{
    /// <summary><c>BID</c>: The bid. Value: a number.</summary>
    public const string Bid = "BID";
    /// <summary><c>ASK</c>: The ask. Value: a number.</summary>
    public const string Ask = "ASK";
    /// <summary><c>QTM</c>: The quote's time (broker epoch seconds). Value: a number.</summary>
    public const string QuoteTime = "QTM";
    /// <summary><c>CMP</c>: A quote's current price, read by the server when present; the EAs' quotes carry BID, ASK and QTM only. Value: a number.</summary>
    public const string CurrentPrice = "CMP";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Bid, Ask, QuoteTime, CurrentPrice
    });
}
