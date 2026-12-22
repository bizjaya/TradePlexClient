namespace TradePlex;

/// <summary>Pure result of reading a TradingView alert. It contains no host or persistence types.</summary>
public sealed class TradingViewSignalRead
{
    public string Kind { get; set; } = TradingViewSignalReader.KindNotRead;
    public string Reason { get; set; } = "";
    public string Note { get; set; } = "";
    public string AlertId { get; set; } = "";
    public string Symbol { get; set; } = "";
    public List<string> SymbolCandidates { get; set; } = [];
    public string Side { get; set; } = "";
    public string Mode { get; set; } = "";
    public decimal? EntryFrom { get; set; }
    public decimal? SL { get; set; }
    public List<decimal> TPs { get; set; } = [];
    public DateTime DateUtc { get; set; }
    public long MessageId { get; set; }
    public string Text { get; set; } = "";
    public string SlUnits { get; set; } = "Price";
    public string TpUnits { get; set; } = "Price";
    /// <summary>NONE, QUANTITY, or MONEY (<see cref="TradingViewSignalReader.SizeNone"/> and its siblings).</summary>
    public string SizeKind { get; set; } = TradingViewSignalReader.SizeNone;
    /// <summary>The alert key the size was read from, in lower case: lot, volume, risk or vol_lots for a quantity; amount,
    /// cash or vol_dollar for money. Empty when the alert sent no size.</summary>
    public string SizeKey { get; set; } = "";
    public decimal? Size { get; set; }
}
