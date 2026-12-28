// The keys of the news straddle's plan, events and reports. Names only: every const is the exact key or value on the wire.
namespace TradePlex.Fxs.Wire;

/// <summary>The keys of a news straddle order's plan (an Ordrs row's News object).</summary>
public static class NewsPlan
{
    /// <summary><c>HardSL</c>: Whether the plan's SL sits at the broker. Value: true or false.</summary>
    public const string HardSl = "HardSL";
    /// <summary><c>CycleId</c>: The news cycle's id. Value: a number.</summary>
    public const string CycleId = "CycleId";
    /// <summary><c>ReleaseUtc</c>: When the release comes, UTC. Value: a number.</summary>
    public const string ReleaseUtc = "ReleaseUtc";
    /// <summary><c>ReleaseKind</c>: Which release it is. Value: a name (text).</summary>
    public const string ReleaseKind = "ReleaseKind";
    /// <summary><c>Demo</c>: Whether the plan runs on a demo account. Value: true or false.</summary>
    public const string Demo = "Demo";
    /// <summary><c>StopPercent</c>: The SL, a percent of price. Value: a number.</summary>
    public const string StopPercent = "StopPercent";
    /// <summary><c>TpMultiple</c>: The TP as a multiple of the SL. Value: a number.</summary>
    public const string TpMultiple = "TpMultiple";
    /// <summary><c>TrailingMultiple</c>: The TS as a multiple of the SL. Value: a number.</summary>
    public const string TrailingMultiple = "TrailingMultiple";
    /// <summary><c>LotFactor</c>: The lot factor of each flip. Value: a number.</summary>
    public const string LotFactor = "LotFactor";
    /// <summary><c>MaximumFlips</c>: The most flips. Value: a number.</summary>
    public const string MaximumFlips = "MaximumFlips";
    /// <summary><c>CapPercent</c>: The cap, a percent of equity. Value: a number.</summary>
    public const string CapPercent = "CapPercent";
    /// <summary><c>ArmMinutes</c>: When the plan arms before the release, in minutes. Value: a number.</summary>
    public const string ArmMinutes = "ArmMinutes";
    /// <summary><c>WithdrawalMinutes</c>: When the plan withdraws after the release, in minutes. Value: a number.</summary>
    public const string WithdrawalMinutes = "WithdrawalMinutes";
    /// <summary><c>CloseHours</c>: When the plan closes after the release, in hours. Value: a number.</summary>
    public const string CloseHours = "CloseHours";
    /// <summary><c>LargestFirstLot</c>: The largest first lot. Value: a number.</summary>
    public const string LargestFirstLot = "LargestFirstLot";
    /// <summary><c>NFP</c>: Whether the plan arms on NFP. Value: true or false.</summary>
    public const string Nfp = "NFP";
    /// <summary><c>FOMC</c>: Whether the plan arms on FOMC. Value: true or false.</summary>
    public const string Fomc = "FOMC";
    /// <summary><c>CPI</c>: Whether the plan arms on CPI. Value: true or false.</summary>
    public const string Cpi = "CPI";
    /// <summary><c>CLAIMS</c>: Whether the plan arms on jobless claims. Value: true or false.</summary>
    public const string Claims = "CLAIMS";
    /// <summary><c>PPI</c>: Whether the plan arms on PPI. Value: true or false.</summary>
    public const string Ppi = "PPI";
    /// <summary><c>RETAIL</c>: Whether the plan arms on retail sales. Value: true or false.</summary>
    public const string Retail = "RETAIL";
    /// <summary><c>PCE</c>: Whether the plan arms on PCE. Value: true or false.</summary>
    public const string Pce = "PCE";
    /// <summary><c>GDP</c>: Whether the plan arms on GDP. Value: true or false.</summary>
    public const string Gdp = "GDP";
    /// <summary><c>RATE</c>: Whether the plan arms on a rate decision. Value: true or false.</summary>
    public const string Rate = "RATE";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        HardSl, CycleId, ReleaseUtc, ReleaseKind, Demo, StopPercent, TpMultiple, TrailingMultiple, LotFactor,
        MaximumFlips, CapPercent, ArmMinutes, WithdrawalMinutes, CloseHours, LargestFirstLot, Nfp, Fomc, Cpi, Claims,
        Ppi, Retail, Pce, Gdp, Rate
    });
}

/// <summary>The keys of one NewsEvents row.</summary>
public static class NewsEvent
{
    /// <summary><c>CycleId</c>: The news cycle's id. Value: a number.</summary>
    public const string CycleId = "CycleId";
    /// <summary><c>Sequence</c>: The event's sequence in its cycle. Value: a number.</summary>
    public const string Sequence = "Sequence";
    /// <summary><c>Symbol</c>: The broker symbol. Value: text.</summary>
    public const string Symbol = "Symbol";
    /// <summary><c>Event</c>: What happened. Value: a name (text).</summary>
    public const string Event = "Event";
    /// <summary><c>Reason</c>: Why. Value: a name (text).</summary>
    public const string Reason = "Reason";
    /// <summary><c>Ticket</c>: The ticket it concerns. Value: a number.</summary>
    public const string Ticket = "Ticket";
    /// <summary><c>CRSN</c>: The close reason, when a ticket closed. Value: a name (text) from <see cref="TradePlex.Fxs.Wire.CloseReason"/>.</summary>
    public const string CloseReason = "CRSN";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        CycleId, Sequence, Symbol, Event, Reason, Ticket, CloseReason
    });
}

/// <summary>The keys of the news calendar report's body.</summary>
public static class Calendar
{
    /// <summary><c>ACCTID</c>: The broker login. Value: text.</summary>
    public const string AccountId = "ACCTID";
    /// <summary><c>SVRNAME</c>: The broker server's name. Value: text.</summary>
    public const string ServerName = "SVRNAME";
    /// <summary><c>ServerOffsetSeconds</c>: Broker server time minus UTC, in seconds. Value: a number.</summary>
    public const string ServerOffsetSeconds = "ServerOffsetSeconds";
    /// <summary><c>Events</c>: The calendar's events (keys: CalendarEvent). Value: a list (keys: CalendarEvent).</summary>
    public const string Events = "Events";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        AccountId, ServerName, ServerOffsetSeconds, Events
    });
}

/// <summary>The keys of one news calendar event.</summary>
public static class CalendarEvent
{
    /// <summary><c>ReleaseId</c>: The release's id. Value: a number.</summary>
    public const string ReleaseId = "ReleaseId";
    /// <summary><c>EventId</c>: The event's id. Value: a number.</summary>
    public const string EventId = "EventId";
    /// <summary><c>Name</c>: The event's name. Value: text.</summary>
    public const string Name = "Name";
    /// <summary><c>Kind</c>: The event's kind. Value: a name (text).</summary>
    public const string Kind = "Kind";
    /// <summary><c>Importance</c>: The event's importance. Value: a number.</summary>
    public const string Importance = "Importance";
    /// <summary><c>ScheduledServer</c>: When it is scheduled, broker server time. Value: a number.</summary>
    public const string ScheduledServer = "ScheduledServer";
    /// <summary><c>ScheduledUtc</c>: When it is scheduled, UTC. Value: a number.</summary>
    public const string ScheduledUtc = "ScheduledUtc";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        ReleaseId, EventId, Name, Kind, Importance, ScheduledServer, ScheduledUtc
    });
}

/// <summary>The keys of the news tick report's body.</summary>
public static class TickChunk
{
    /// <summary><c>ACCTID</c>: The broker login. Value: text.</summary>
    public const string AccountId = "ACCTID";
    /// <summary><c>SVRNAME</c>: The broker server's name. Value: text.</summary>
    public const string ServerName = "SVRNAME";
    /// <summary><c>CycleId</c>: The news cycle's id. Value: a number.</summary>
    public const string CycleId = "CycleId";
    /// <summary><c>ReleaseUtc</c>: When the release came, UTC. Value: a number.</summary>
    public const string ReleaseUtc = "ReleaseUtc";
    /// <summary><c>Symbol</c>: The broker symbol. Value: text.</summary>
    public const string Symbol = "Symbol";
    /// <summary><c>Base</c>: The base currency. Value: text.</summary>
    public const string Base = "Base";
    /// <summary><c>Quote</c>: The quote currency. Value: text.</summary>
    public const string Quote = "Quote";
    /// <summary><c>Chunk</c>: The chunk's number. Value: a number.</summary>
    public const string Chunk = "Chunk";
    /// <summary><c>Last</c>: Whether this is the last chunk. Value: true or false.</summary>
    public const string Last = "Last";
    /// <summary><c>NoTicks</c>: Whether the terminal had no ticks. Value: true or false.</summary>
    public const string NoTicks = "NoTicks";
    /// <summary><c>Error</c>: The terminal's error, if any. Value: a number.</summary>
    public const string Error = "Error";
    /// <summary><c>Ticks</c>: The ticks (keys: Tick). Value: a list (keys: Tick).</summary>
    public const string Ticks = "Ticks";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        AccountId, ServerName, CycleId, ReleaseUtc, Symbol, Base, Quote, Chunk, Last, NoTicks, Error, Ticks
    });
}

/// <summary>The keys of one tick in a tick report.</summary>
public static class Tick
{
    /// <summary><c>TimeMsc</c>: The tick's time, in milliseconds. Value: a number.</summary>
    public const string TimeMsc = "TimeMsc";
    /// <summary><c>Bid</c>: The bid. Value: a number.</summary>
    public const string Bid = "Bid";
    /// <summary><c>Ask</c>: The ask. Value: a number.</summary>
    public const string Ask = "Ask";
    /// <summary><c>Last</c>: The last price. Value: a number.</summary>
    public const string Last = "Last";
    /// <summary><c>Volume</c>: The volume. Value: a number.</summary>
    public const string Volume = "Volume";
    /// <summary><c>Flags</c>: The tick's flags. Value: a number.</summary>
    public const string Flags = "Flags";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        TimeMsc, Bid, Ask, Last, Volume, Flags
    });
}
