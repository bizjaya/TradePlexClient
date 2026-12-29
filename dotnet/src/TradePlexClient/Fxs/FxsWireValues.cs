// The string values the sync carries. Names only: every const is the exact key or value on the wire.
namespace TradePlex.Fxs.Wire;

/// <summary>The terminal's account trade mode, as ACCTMODE. A contest account counts as demo.</summary>
public static class AccountMode
{
    /// <summary><c>DEMO</c>: A demo account.</summary>
    public const string Demo = "DEMO";
    /// <summary><c>CONTEST</c>: A contest account (demo).</summary>
    public const string Contest = "CONTEST";
    /// <summary><c>REAL</c>: A real account.</summary>
    public const string Real = "REAL";

    /// <summary>Every value in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[] { Demo, Contest, Real });
}

/// <summary>The order verbs (FXACT), as the ACT value. Every verb names a side through OTY and DIR.</summary>
public static class Verb
{
    /// <summary><c>NONE</c>: No verb.</summary>
    public const string None = "NONE";
    /// <summary><c>NEW</c>: Start a book on a flat side.</summary>
    public const string New = "NEW";
    /// <summary><c>AVL</c>: DCA at a new level.</summary>
    public const string AddLevel = "AVL";
    /// <summary><c>AVG</c>: DCA as a new group.</summary>
    public const string AddGroup = "AVG";
    /// <summary><c>CLO</c>: Close one trade.</summary>
    public const string Close = "CLO";
    /// <summary><c>CLA</c>: Close every trade on the side.</summary>
    public const string CloseAll = "CLA";
    /// <summary><c>CLG</c>: Close the side's newest group.</summary>
    public const string CloseGroup = "CLG";
    /// <summary><c>STP</c>: Close the side and stop it until it is enabled again.</summary>
    public const string Stop = "STP";
    /// <summary><c>CSL</c>: Clear the side's SL.</summary>
    public const string ClearSl = "CSL";
    /// <summary><c>MOD</c>: Change a ticket's exits.</summary>
    public const string Modify = "MOD";
    /// <summary><c>RBL</c>: Rebalance the account.</summary>
    public const string Rebalance = "RBL";
    /// <summary><c>ARM</c>: Arm a news straddle.</summary>
    public const string Arm = "ARM";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        None, New, AddLevel, AddGroup, Close, CloseAll, CloseGroup, Stop, ClearSl, Modify, Rebalance, Arm
    });
}

/// <summary>The order statuses, as the ORD value.</summary>
public static class OrderStatus
{
    /// <summary><c>NONE</c>: No status.</summary>
    public const string None = "NONE";
    /// <summary><c>OPN</c>: Waiting for the EA.</summary>
    public const string Open = "OPN";
    /// <summary><c>EXD</c>: Expired before the EA took it.</summary>
    public const string Expired = "EXD";
    /// <summary><c>FIL</c>: Executed.</summary>
    public const string Filled = "FIL";
    /// <summary><c>REJ</c>: Refused.</summary>
    public const string Rejected = "REJ";
    /// <summary><c>CLD</c>: Closed.</summary>
    public const string Closed = "CLD";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        None, Open, Expired, Filled, Rejected, Closed
    });
}

/// <summary>The approval states, as the SIG value.</summary>
public static class SignalState
{
    /// <summary><c>NONE</c>: No approval state.</summary>
    public const string None = "NONE";
    /// <summary><c>WAITING</c>: Waiting for an answer.</summary>
    public const string Waiting = "WAITING";
    /// <summary><c>ALERT</c>: A proposal for the member to accept.</summary>
    public const string Alert = "ALERT";
    /// <summary><c>ACCEPT</c>: Accepted: the order may execute.</summary>
    public const string Accept = "ACCEPT";
    /// <summary><c>REJECT</c>: Rejected.</summary>
    public const string Reject = "REJECT";
    /// <summary><c>IGNORE</c>: Ignored.</summary>
    public const string Ignore = "IGNORE";
    /// <summary><c>CLOSED</c>: Closed.</summary>
    public const string Closed = "CLOSED";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        None, Waiting, Alert, Accept, Reject, Ignore, Closed
    });
}

/// <summary>The order types, as the OTY value.</summary>
public static class OrderType
{
    /// <summary><c>OP_BUY</c>: A BUY trade.</summary>
    public const string Buy = "OP_BUY";
    /// <summary><c>OP_SELL</c>: A SELL trade.</summary>
    public const string Sell = "OP_SELL";
    /// <summary><c>OP_BUYLIMIT</c>: A BUY limit order.</summary>
    public const string BuyLimit = "OP_BUYLIMIT";
    /// <summary><c>OP_SELLLIMIT</c>: A SELL limit order.</summary>
    public const string SellLimit = "OP_SELLLIMIT";
    /// <summary><c>OP_BUYSTOP</c>: A BUY stop order.</summary>
    public const string BuyStop = "OP_BUYSTOP";
    /// <summary><c>OP_SELLSTOP</c>: A SELL stop order.</summary>
    public const string SellStop = "OP_SELLSTOP";
    /// <summary><c>OP_UNKNOWN</c>: A type the EA cannot name (a stop-limit order, for example); the EA reports it, a server
    /// never sends it.</summary>
    public const string Unknown = "OP_UNKNOWN";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Buy, Sell, BuyLimit, SellLimit, BuyStop, SellStop, Unknown
    });
}

/// <summary>The sides, as the DIR value.</summary>
public static class Direction
{
    /// <summary><c>N</c>: No side.</summary>
    public const string None = "N";
    /// <summary><c>B</c>: BUY.</summary>
    public const string Buy = "B";
    /// <summary><c>S</c>: SELL.</summary>
    public const string Sell = "S";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        None, Buy, Sell
    });
}

/// <summary>The row kinds, as the OKI value.</summary>
public static class OrderKind
{
    /// <summary><c>MO</c>: An open trade.</summary>
    public const string Market = "MO";
    /// <summary><c>PO</c>: A pending order.</summary>
    public const string Pending = "PO";
    /// <summary><c>HO</c>: A closed trade.</summary>
    public const string History = "HO";
    /// <summary><c>NO</c>: An order the server sent.</summary>
    public const string New = "NO";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Market, Pending, History, New
    });
}

/// <summary>Why a trade closed, as the CRSN value.</summary>
public static class CloseReason
{
    /// <summary><c>UNK</c>: Not known.</summary>
    public const string Unknown = "UNK";
    /// <summary><c>TP</c>: Its TP.</summary>
    public const string Tp = "TP";
    /// <summary><c>SL</c>: Its SL.</summary>
    public const string Sl = "SL";
    /// <summary><c>TS</c>: Its TS.</summary>
    public const string Ts = "TS";
    /// <summary><c>GTP</c>: The group's TP.</summary>
    public const string GroupTp = "GTP";
    /// <summary><c>API</c>: A close verb from the server.</summary>
    public const string Api = "API";
    /// <summary><c>EA</c>: The EA's own panel.</summary>
    public const string Ea = "EA";
    /// <summary><c>MAN</c>: By hand.</summary>
    public const string Manual = "MAN";
    /// <summary><c>SO</c>: The broker's stop-out.</summary>
    public const string StopOut = "SO";
    /// <summary><c>RBL</c>: Rebalance.</summary>
    public const string Rebalance = "RBL";
    /// <summary><c>DAY</c>: The day stop.</summary>
    public const string DayStop = "DAY";
    /// <summary><c>ETRAIL</c>: The early trail (retired).</summary>
    public const string EarlyTrail = "ETRAIL";
    /// <summary><c>BE</c>: Break-even.</summary>
    public const string BreakEven = "BE";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Unknown, Tp, Sl, Ts, GroupTp, Api, Ea, Manual, StopOut, Rebalance, DayStop, EarlyTrail, BreakEven
    });
}

/// <summary>Who closed a trade, as the CRSRC value.</summary>
public static class CloseSource
{
    /// <summary><c>EA</c>: The EA.</summary>
    public const string Ea = "EA";
    /// <summary><c>BROKER</c>: The broker.</summary>
    public const string Broker = "BROKER";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Ea, Broker
    });
}
