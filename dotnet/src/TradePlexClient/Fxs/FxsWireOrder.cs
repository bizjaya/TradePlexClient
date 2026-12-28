// The keys of an order row. Names only: every const is the exact key or value on the wire.
namespace TradePlex.Fxs.Wire;

/// <summary>The keys of one order row, both ways: the request's MO, PO, HO and NO rows and the reply's Ordrs rows.</summary>
public static class Order
{
    /// <summary><c>OID</c>: The server's order number; 0 on a trade the server did not send. Value: a number.</summary>
    public const string OrderId = "OID";
    /// <summary><c>TID</c>: The broker ticket (the position id on MT5). Value: a number.</summary>
    public const string Ticket = "TID";
    /// <summary><c>FID</c>: The server's string id for the row; the EA matches a reply row by it first, then by OID. Value: text.</summary>
    public const string ServerRowId = "FID";
    /// <summary><c>SYM</c>: The broker symbol. Value: text.</summary>
    public const string Symbol = "SYM";
    /// <summary><c>ACT</c>: The verb. Value: a name (text) from <see cref="TradePlex.Fxs.Wire.Verb"/>; the EA also reads the FXACT number.</summary>
    public const string Action = "ACT";
    /// <summary><c>OTY</c>: The order type; it must agree with DIR. Value: a name (text) from <see cref="TradePlex.Fxs.Wire.OrderType"/>.</summary>
    public const string OrderType = "OTY";
    /// <summary><c>DIR</c>: The side; it must agree with OTY. Value: a name (text) from <see cref="TradePlex.Fxs.Wire.Direction"/>.</summary>
    public const string Direction = "DIR";
    /// <summary><c>OKI</c>: Which list the row belongs to. Value: a name (text) from <see cref="TradePlex.Fxs.Wire.OrderKind"/>.</summary>
    public const string Kind = "OKI";
    /// <summary><c>ORD</c>: The order's status. Value: a name (text) from <see cref="TradePlex.Fxs.Wire.OrderStatus"/>.</summary>
    public const string Status = "ORD";
    /// <summary><c>SIG</c>: The approval state. Value: a name (text) from <see cref="TradePlex.Fxs.Wire.SignalState"/>.</summary>
    public const string Signal = "SIG";
    /// <summary><c>ENA</c>: Whether the order may execute. Value: true or false.</summary>
    public const string Enabled = "ENA";
    /// <summary><c>LOT</c>: The lot size. Value: a number.</summary>
    public const string Lots = "LOT";
    /// <summary><c>MUL</c>: The lot multiplier of a DCA order. Value: a number.</summary>
    public const string Multiplier = "MUL";
    /// <summary><c>PRC</c>: The open price (a pending order's price). Value: a number.</summary>
    public const string Price = "PRC";
    /// <summary><c>CMP</c>: The current market price. Value: a number.</summary>
    public const string CurrentPrice = "CMP";
    /// <summary><c>CLS</c>: The close price. Value: a number.</summary>
    public const string ClosePrice = "CLS";
    /// <summary><c>OMK</c>: The open time (broker epoch seconds); on a reply row, when the server made the order. Value: a number.</summary>
    public const string OpenMark = "OMK";
    /// <summary><c>CMK</c>: The close time (broker epoch seconds). Value: a number.</summary>
    public const string CloseMark = "CMK";
    /// <summary><c>EXP</c>: The pending order's expiry. Value: a number.</summary>
    public const string Expiry = "EXP";
    /// <summary><c>TPP</c>: The order's TP, a percent of price. Value: a number.</summary>
    public const string TpPercent = "TPP";
    /// <summary><c>SLP</c>: The order's own SL, a percent of price. Value: a number.</summary>
    public const string SlPercent = "SLP";
    /// <summary><c>TSP</c>: The order's TS, a percent of price. Value: a number.</summary>
    public const string TsPercent = "TSP";
    /// <summary><c>TPPRC</c>: The TP price. Value: a number.</summary>
    public const string TpPrice = "TPPRC";
    /// <summary><c>SLPRC</c>: The SL price. Value: a number.</summary>
    public const string SlPrice = "SLPRC";
    /// <summary><c>EXPRC</c>: Whether the order's exits are given as prices. Value: true or false.</summary>
    public const string ExitsByPrice = "EXPRC";
    /// <summary><c>OWNX</c>: Whether the order keeps exits of its own. Value: true or false.</summary>
    public const string OwnExits = "OWNX";
    /// <summary><c>REL</c>: On a MOD: release an adopted ticket's kept exits. Value: true or false.</summary>
    public const string ReleaseExits = "REL";
    /// <summary><c>ADP</c>: The ticket was adopted from outside the server's orders. Value: true or false.</summary>
    public const string Adopted = "ADP";
    /// <summary><c>FtrdAuto</c>: The order comes from the automatic trader. Value: true or false.</summary>
    public const string TraderAuto = "FtrdAuto";
    /// <summary><c>GRP</c>: The DCA group number (CG). Value: a number.</summary>
    public const string Group = "GRP";
    /// <summary><c>LEV</c>: The DCA level number (CL). Value: a number.</summary>
    public const string Level = "LEV";
    /// <summary><c>MGX</c>: The order's magic number. Value: a number.</summary>
    public const string Magic = "MGX";
    /// <summary><c>PRO</c>: The trade's net result, swap and commission included. Value: a number.</summary>
    public const string Profit = "PRO";
    /// <summary><c>SWP</c>: The swap inside PRO. Value: a number.</summary>
    public const string Swap = "SWP";
    /// <summary><c>COMM</c>: The commission inside PRO. Value: a number.</summary>
    public const string Commission = "COMM";
    /// <summary><c>MD5</c>: The row's hash. Value: text.</summary>
    public const string Hash = "MD5";
    /// <summary><c>COM</c>: The order comment. Value: text.</summary>
    public const string Comment = "COM";
    /// <summary><c>MSG</c>: A message on the order (a refusal's words). Value: text.</summary>
    public const string Message = "MSG";
    /// <summary><c>ERR</c>: The error code on a refused order. Value: text.</summary>
    public const string Error = "ERR";
    /// <summary><c>CRSN</c>: Why the trade closed. Value: a name (text) from <see cref="TradePlex.Fxs.Wire.CloseReason"/>.</summary>
    public const string CloseReason = "CRSN";
    /// <summary><c>CRSRC</c>: Who closed it. Value: a name (text) from <see cref="TradePlex.Fxs.Wire.CloseSource"/>.</summary>
    public const string CloseSource = "CRSRC";
    /// <summary><c>SVROFFSEC</c>: Broker server time minus UTC when the row was written, in seconds. Value: a number.</summary>
    public const string ServerOffsetSeconds = "SVROFFSEC";
    /// <summary><c>News</c>: A news straddle order's plan (keys: NewsPlan). Value: an object (keys: NewsPlan).</summary>
    public const string News = "News";
    /// <summary><c>ExitTPPRC</c>: The TP price the EA's exits hold for the ticket. Value: a number.</summary>
    public const string ExitTpPrice = "ExitTPPRC";
    /// <summary><c>ExitSLPRC</c>: The SL price the EA's exits hold for the ticket. Value: a number.</summary>
    public const string ExitSlPrice = "ExitSLPRC";
    /// <summary><c>ExitTSLevel</c>: The TS level the EA holds for the ticket. Value: a number.</summary>
    public const string ExitTsLevel = "ExitTSLevel";
    /// <summary><c>ExitBELevel</c>: The break-even level the EA holds for the ticket. Value: a number.</summary>
    public const string ExitBeLevel = "ExitBELevel";
    /// <summary><c>ExitBEAt</c>: When break-even first armed for the ticket (Unix seconds). Value: a number.</summary>
    public const string ExitBeAt = "ExitBEAt";
    /// <summary><c>ExitBEKind</c>: Which break-even armed first for the ticket. Value: a number.</summary>
    public const string ExitBeKind = "ExitBEKind";
    /// <summary><c>ExitSLWhy</c>: Why the ticket's SL field holds its price (a close reason). Value: text.</summary>
    public const string ExitSlWhy = "ExitSLWhy";
    /// <summary><c>ExitTPNotch</c>: The ticket's TP notch (off, virtual or hard). Value: a number.</summary>
    public const string ExitTpNotch = "ExitTPNotch";
    /// <summary><c>ExitSLNotch</c>: The ticket's SL notch. Value: a number.</summary>
    public const string ExitSlNotch = "ExitSLNotch";
    /// <summary><c>ExitTSNotch</c>: The ticket's TS notch. Value: a number.</summary>
    public const string ExitTsNotch = "ExitTSNotch";
    /// <summary><c>ExitTSArmed</c>: Whether the ticket's TS has armed. Value: true or false.</summary>
    public const string ExitTsArmed = "ExitTSArmed";
    /// <summary><c>ExitTSOnSLField</c>: Whether the TS sits in the ticket's SL field. Value: true or false.</summary>
    public const string ExitTsOnSlField = "ExitTSOnSLField";
    /// <summary><c>ExitErr</c>: The broker error from the EA's last exit change, 0 for none. Value: a number.</summary>
    public const string ExitError = "ExitErr";
    /// <summary><c>ExitFix</c>: Whether the EA corrected the ticket's exits. Value: true or false.</summary>
    public const string ExitFix = "ExitFix";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        OrderId, Ticket, ServerRowId, Symbol, Action, OrderType, Direction, Kind, Status, Signal, Enabled, Lots,
        Multiplier, Price, CurrentPrice, ClosePrice, OpenMark, CloseMark, Expiry, TpPercent, SlPercent, TsPercent,
        TpPrice, SlPrice, ExitsByPrice, OwnExits, ReleaseExits, Adopted, TraderAuto, Group, Level, Magic, Profit, Swap,
        Commission, Hash, Comment, Message, Error, CloseReason, CloseSource, ServerOffsetSeconds, News, ExitTpPrice,
        ExitSlPrice, ExitTsLevel, ExitBeLevel, ExitBeAt, ExitBeKind, ExitSlWhy, ExitTpNotch, ExitSlNotch, ExitTsNotch,
        ExitTsArmed, ExitTsOnSlField, ExitError, ExitFix
    });
}
