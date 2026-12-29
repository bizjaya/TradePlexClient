// The routes, headers and top-level keys of the EA sync. Names only: every const is the exact key or value on the wire.
namespace TradePlex.Fxs.Wire;

/// <summary>The HTTP routes the EA calls, and their parts.</summary>
public static class Route
{
    /// <summary><c>pub</c>: The routes' first segment (the public area).</summary>
    public const string Area = "pub";
    /// <summary><c>fxs</c>: The routes' second segment.</summary>
    public const string Base = "fxs";
    /// <summary><c>sync</c>: The sync route's last segment.</summary>
    public const string SyncSegment = "sync";
    /// <summary><c>calendar</c>: The news calendar report's last segment.</summary>
    public const string CalendarSegment = "calendar";
    /// <summary><c>ticks</c>: The news tick report's last segment.</summary>
    public const string TicksSegment = "ticks";
    /// <summary><c>/pub/fxs/sync</c>: The sync: the EA posts the request and reads the reply.</summary>
    public const string Sync = "/pub/fxs/sync";
    /// <summary><c>/pub/fxs/calendar</c>: The news calendar report (MT5 only today).</summary>
    public const string Calendar = "/pub/fxs/calendar";
    /// <summary><c>/pub/fxs/ticks</c>: The news tick report (MT5 only today).</summary>
    public const string Ticks = "/pub/fxs/ticks";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Area, Base, SyncSegment, CalendarSegment, TicksSegment, Sync, Calendar, Ticks
    });
}

/// <summary>The HTTP headers on the EA's calls.</summary>
public static class Header
{
    /// <summary><c>X-Terminal-Key</c>: The terminal's key on every call, under a brand-neutral name.</summary>
    public const string TerminalKey = "X-Terminal-Key";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        TerminalKey
    });
}

/// <summary>The top-level keys of the sync request the EA posts.</summary>
public static class SyncRequest
{
    /// <summary><c>ACCTID</c>: The broker login, as a string. Value: text.</summary>
    public const string AccountId = "ACCTID";
    /// <summary><c>SVRNAME</c>: The broker server's name. Value: text.</summary>
    public const string ServerName = "SVRNAME";
    /// <summary><c>ACCTMODE</c>: The terminal's own account trade mode. Value: a name (text): DEMO, CONTEST or REAL.</summary>
    public const string AccountMode = "ACCTMODE";
    /// <summary><c>ACCTNAME</c>: The account holder's name as the broker reports it. Value: text.</summary>
    public const string AccountName = "ACCTNAME";
    /// <summary><c>SVROFFSEC</c>: Broker server time minus UTC, in seconds. Value: a number.</summary>
    public const string ServerOffsetSeconds = "SVROFFSEC";
    /// <summary><c>MAXDLYSECS</c>: How long an order intent stays valid before the EA rejects it, in seconds. Value: a number.</summary>
    public const string MaxDelaySeconds = "MAXDLYSECS";
    /// <summary><c>SYNCSECS</c>: The EA's sync interval, in seconds. Value: a number.</summary>
    public const string SyncSeconds = "SYNCSECS";
    /// <summary><c>PINGMS</c>: The terminal's last ping to the broker, in milliseconds (0 when not connected). Value: a number.</summary>
    public const string PingMs = "PINGMS";
    /// <summary><c>META</c>: Free text the EA adds about itself. Value: text.</summary>
    public const string Meta = "META";
    /// <summary><c>ACCTBAL</c>: Account balance. Value: a number.</summary>
    public const string Balance = "ACCTBAL";
    /// <summary><c>ACCTEQT</c>: Account equity. Value: a number.</summary>
    public const string Equity = "ACCTEQT";
    /// <summary><c>DAYHALT</c>: True once the day's target or floor was hit. Value: true or false.</summary>
    public const string DayHalt = "DAYHALT";
    /// <summary><c>DAYEQ0</c>: The broker day's starting equity. Value: a number.</summary>
    public const string DayStartEquity = "DAYEQ0";
    /// <summary><c>ACCTMGN</c>: Margin in use. Value: a number.</summary>
    public const string Margin = "ACCTMGN";
    /// <summary><c>ACCTMGNFREE</c>: Free margin. Value: a number.</summary>
    public const string FreeMargin = "ACCTMGNFREE";
    /// <summary><c>ACCTMGNLVL</c>: Margin level, in percent. Value: a number.</summary>
    public const string MarginLevel = "ACCTMGNLVL";
    /// <summary><c>ACCTLEV</c>: Account leverage. Value: a number.</summary>
    public const string Leverage = "ACCTLEV";
    /// <summary><c>ACCTMGNCALL</c>: The broker's margin call level. Value: a number.</summary>
    public const string MarginCall = "ACCTMGNCALL";
    /// <summary><c>ACCTMGNSO</c>: The broker's stop-out level. Value: a number.</summary>
    public const string StopOut = "ACCTMGNSO";
    /// <summary><c>ACCTMGNSOMODE</c>: How the stop-out level reads: MONEY or PERCENT. Value: a name (text): MONEY or PERCENT.</summary>
    public const string StopOutMode = "ACCTMGNSOMODE";
    /// <summary><c>TERMNAME</c>: The terminal's name. Value: text.</summary>
    public const string TerminalName = "TERMNAME";
    /// <summary><c>TERMID</c>: The terminal's own id (one EA per account). Value: text.</summary>
    public const string TerminalId = "TERMID";
    /// <summary><c>TERMSTART</c>: When the terminal's EA started, UTC. Value: text.</summary>
    public const string TerminalStart = "TERMSTART";
    /// <summary><c>CANTRADE</c>: Whether the terminal and the EA may trade. Value: true or false.</summary>
    public const string CanTrade = "CANTRADE";
    /// <summary><c>BRKRNAME</c>: The broker company's name. Value: text.</summary>
    public const string BrokerName = "BRKRNAME";
    /// <summary><c>SYM</c>: The symbol of the chart the EA runs on. Value: text.</summary>
    public const string ChartSymbol = "SYM";
    /// <summary><c>max</c>: The EA's row cap for one sync (10). Value: a number.</summary>
    public const string Max = "max";
    /// <summary><c>stgSync</c>: True when the request carries the EA's settings (AccStg, Stngs). Value: true or false.</summary>
    public const string SettingsSync = "stgSync";
    /// <summary><c>AccStg</c>: The EA's account settings (keys: AccountSettings). Value: an object (keys: AccountSettings).</summary>
    public const string AccountSettings = "AccStg";
    /// <summary><c>Stngs</c>: The EA's settings by symbol (keys: SymbolSettings). Value: an object of symbol objects (keys: SymbolSettings).</summary>
    public const string SymbolSettings = "Stngs";
    /// <summary><c>EnSymList</c>: The symbols enabled on the EA. Value: a list of symbol names (text).</summary>
    public const string EnabledSymbols = "EnSymList";
    /// <summary><c>AvlSymList</c>: The symbols the EA can trade. Value: a list of symbol names (text).</summary>
    public const string AvailableSymbols = "AvlSymList";
    /// <summary><c>AllSymList</c>: Every symbol the broker lists. Value: a list of symbol names (text).</summary>
    public const string AllSymbols = "AllSymList";
    /// <summary><c>SymSelErr</c>: Symbols the MT4 EA could not select. Value: a list of symbol names (text).</summary>
    public const string SymbolSelectErrors = "SymSelErr";
    /// <summary><c>ACCTHASH</c>: A hash of the account block. Value: text.</summary>
    public const string AccountHash = "ACCTHASH";
    /// <summary><c>MO</c>: Open trades (keys: Order). Value: a list of order rows (keys: Order).</summary>
    public const string MarketOrders = "MO";
    /// <summary><c>MOTOT</c>: How many open trades the terminal holds. Value: a number.</summary>
    public const string MarketOrderTotal = "MOTOT";
    /// <summary><c>MOALL</c>: True when MO lists every open trade. Value: true or false.</summary>
    public const string MarketOrderAll = "MOALL";
    /// <summary><c>PO</c>: Pending orders (keys: Order). Value: a list of order rows (keys: Order).</summary>
    public const string PendingOrders = "PO";
    /// <summary><c>POTOT</c>: How many pending orders the terminal holds. Value: a number.</summary>
    public const string PendingOrderTotal = "POTOT";
    /// <summary><c>HO</c>: Closed trades not yet acknowledged (keys: Order). Value: a list of order rows (keys: Order).</summary>
    public const string HistoryOrders = "HO";
    /// <summary><c>NO</c>: The EA's answers on the orders the server sent (keys: Order). Value: a list of order rows (keys: Order).</summary>
    public const string NewOrders = "NO";
    /// <summary><c>POSNS</c>: Each symbol's book, by symbol (keys: Position). Value: an object of symbol objects (keys: Position).</summary>
    public const string Positions = "POSNS";
    /// <summary><c>QUOTES</c>: The latest quote by symbol (keys: Quote). Value: an object of symbol objects (keys: Quote).</summary>
    public const string Quotes = "QUOTES";
    /// <summary><c>PAIRS</c>: Each symbol's broker specification, by symbol (keys: Pair). Value: an object of symbol objects (keys: Pair).</summary>
    public const string Pairs = "PAIRS";
    /// <summary><c>NewsEvents</c>: News straddle events since the last acknowledgement (keys: NewsEvent). Value: an object (keys: NewsEvent).</summary>
    public const string NewsEvents = "NewsEvents";
    /// <summary><c>EANAME</c>: The EA's name, sent beside EAVER by an EA build that reports its version. Value: text.</summary>
    public const string EaName = "EANAME";
    /// <summary><c>EAVER</c>: The EA's version, for the server's update prompt. Value: text.</summary>
    public const string EaVersion = "EAVER";
    /// <summary><c>EABUILD</c>: When the EA was compiled (date and minutes), sent beside EAVER. Value: text.</summary>
    public const string EaBuild = "EABUILD";
    /// <summary><c>MARGIN_CCY</c>: The account's margin currency, read at the request root before the pairs' own MARGIN_CCY; no EA sends it here. Value: text.</summary>
    public const string MarginCurrency = "MARGIN_CCY";
    /// <summary><c>OMK</c>: The sync's broker-time mark, read at the request root; no EA sends it here (order rows carry their own OMK). Value: a number.</summary>
    public const string SyncMark = "OMK";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        AccountId, ServerName, AccountMode, AccountName, ServerOffsetSeconds, MaxDelaySeconds, SyncSeconds, PingMs, Meta, Balance,
        Equity, DayHalt, DayStartEquity, Margin, FreeMargin, MarginLevel, Leverage, MarginCall, StopOut, StopOutMode,
        TerminalName, TerminalId, TerminalStart, CanTrade, BrokerName, ChartSymbol, Max, SettingsSync, AccountSettings,
        SymbolSettings, EnabledSymbols, AvailableSymbols, AllSymbols, SymbolSelectErrors, AccountHash, MarketOrders,
        MarketOrderTotal, MarketOrderAll, PendingOrders, PendingOrderTotal, HistoryOrders, NewOrders, Positions,
        Quotes, Pairs, NewsEvents, EaName, EaVersion, EaBuild, MarginCurrency, SyncMark
    });
}

/// <summary>The top-level keys of the sync reply the server returns.</summary>
public static class SyncReply
{
    /// <summary><c>IDLE</c>: True when another terminal holds the account; the EA trades nothing. Value: true or false (the EA also takes the number 1 as true).</summary>
    public const string Idle = "IDLE";
    /// <summary><c>TERMNAME</c>: With IDLE: the name of the terminal holding the account. Value: text.</summary>
    public const string TerminalName = "TERMNAME";
    /// <summary><c>TERMSTART</c>: With IDLE: when that terminal started. Value: text (the EA ignores a number).</summary>
    public const string TerminalStart = "TERMSTART";
    /// <summary><c>Ordrs</c>: The orders for the EA to act on (keys: Order). Value: a list of order rows (keys: Order).</summary>
    public const string Orders = "Ordrs";
    /// <summary><c>AccStg</c>: The account settings the EA applies (keys: AccountSettings). Value: an object (keys: AccountSettings).</summary>
    public const string AccountSettings = "AccStg";
    /// <summary><c>Stngs</c>: The settings by symbol the EA applies (keys: SymbolSettings). Value: an object of symbol objects (keys: SymbolSettings).</summary>
    public const string SymbolSettings = "Stngs";
    /// <summary><c>EnSymList</c>: The symbols the EA trades. Value: a list of symbol names (text).</summary>
    public const string EnabledSymbols = "EnSymList";
    /// <summary><c>HOACK</c>: The hashes of the HO rows the server has stored. Value: a list of MD5 hashes (text).</summary>
    public const string HistoryAck = "HOACK";
    /// <summary><c>NewsAck</c>: The last news event sequence stored, by news cycle id. Value: an object (keys: NewsEvent).</summary>
    public const string NewsAck = "NewsAck";
    /// <summary><c>trigSendPairs</c>: True when the server wants the PAIRS block on the next sync. Value: true or false (the EA also takes the number 1 as true).</summary>
    public const string SendPairs = "trigSendPairs";
    /// <summary><c>trigAskStngs</c>: Asks the EA to send its settings. Value: true or false (the EA also takes the number 1 as true).</summary>
    public const string AskSettings = "trigAskStngs";
    /// <summary><c>Fin</c>: The signal block by symbol, then side (keys: FinSide). Value: an object of symbol objects, each with B and S (keys: FinSide).</summary>
    public const string Fin = "Fin";
    /// <summary><c>FinStg</c>: The linked strategy's facts (keys: FinSettings). Value: an object (keys: FinSettings).</summary>
    public const string FinSettings = "FinStg";
    /// <summary><c>EAVERLATEST</c>: The latest EA version, for the EA's update prompt. Value: text.</summary>
    public const string EaLatest = "EAVERLATEST";
    /// <summary><c>EAVERMIN</c>: The oldest EA version that may open trades, for the EA's update prompt. Value: text.</summary>
    public const string EaMinimum = "EAVERMIN";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Idle, TerminalName, TerminalStart, Orders, AccountSettings, SymbolSettings, EnabledSymbols, HistoryAck,
        NewsAck, SendPairs, AskSettings, Fin, FinSettings, EaLatest, EaMinimum
    });
}
