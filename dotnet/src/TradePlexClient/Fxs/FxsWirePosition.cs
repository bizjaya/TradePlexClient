// The keys of a symbol's book. Names only: every const is the exact key or value on the wire.
namespace TradePlex.Fxs.Wire;

/// <summary>The keys of one symbol's book in POSNS.</summary>
public static class Position
{
    /// <summary><c>MD5</c>: The row's hash. Value: text.</summary>
    public const string Hash = "MD5";
    /// <summary><c>SYM</c>: The broker symbol. Value: text.</summary>
    public const string Symbol = "SYM";
    /// <summary><c>CMP</c>: The current market price. Value: a number.</summary>
    public const string CurrentPrice = "CMP";
    /// <summary><c>BCNT</c>: The BUY side: how many trades the side holds. Value: a number.</summary>
    public const string BuyCount = "BCNT";
    /// <summary><c>BFPRC</c>: The BUY side: the first entry's price. Value: a number.</summary>
    public const string BuyFirstPrice = "BFPRC";
    /// <summary><c>BXPRC</c>: The BUY side: the newest entry's price. Value: a number.</summary>
    public const string BuyNewestPrice = "BXPRC";
    /// <summary><c>BGAVP</c>: The BUY side: the newest group's average price. Value: a number.</summary>
    public const string BuyGroupAverage = "BGAVP";
    /// <summary><c>BWAVP</c>: The BUY side: the side's lot-weighted average price. Value: a number.</summary>
    public const string BuyWeightedAverage = "BWAVP";
    /// <summary><c>BXPRO</c>: The BUY side: the newest trade's profit. Value: a number.</summary>
    public const string BuyNewestProfit = "BXPRO";
    /// <summary><c>BTPRO</c>: The BUY side: the whole side's profit. Value: a number.</summary>
    public const string BuyBookProfit = "BTPRO";
    /// <summary><c>BGPRO</c>: The BUY side: the newest group's profit. Value: a number.</summary>
    public const string BuyGroupProfit = "BGPRO";
    /// <summary><c>BCPRO</c>: The BUY side: the contra profit. Value: a number.</summary>
    public const string BuyContraProfit = "BCPRO";
    /// <summary><c>BFLOT</c>: The BUY side: the newest group's first lot. Value: a number.</summary>
    public const string BuyGroupFirstLot = "BFLOT";
    /// <summary><c>BXLOT</c>: The BUY side: the newest trade's lot. Value: a number.</summary>
    public const string BuyNewestLot = "BXLOT";
    /// <summary><c>BTLOT</c>: The BUY side: the side's total lots. Value: a number.</summary>
    public const string BuyTotalLots = "BTLOT";
    /// <summary><c>BGLOT</c>: The BUY side: the newest group's lots. Value: a number.</summary>
    public const string BuyGroupLots = "BGLOT";
    /// <summary><c>BHPOS</c>: The BUY side: the sum of the trades in profit. Value: a number.</summary>
    public const string BuyProfitSum = "BHPOS";
    /// <summary><c>BHNEG</c>: The BUY side: the sum of the trades in loss. Value: a number.</summary>
    public const string BuyLossSum = "BHNEG";
    /// <summary><c>BNLP</c>: The BUY side: the next DCA trigger price. Value: a number.</summary>
    public const string BuyNextDcaPrice = "BNLP";
    /// <summary><c>BNLA</c>: The BUY side: NLA (meaning not settled). Value: a number.</summary>
    public const string BuyNla = "BNLA";
    /// <summary><c>BNLD</c>: The BUY side: NLD (meaning not settled). Value: a number.</summary>
    public const string BuyNld = "BNLD";
    /// <summary><c>BNLDRPL</c>: The BUY side: NLDRPL (meaning not settled; always 0). Value: a number.</summary>
    public const string BuyNldRpl = "BNLDRPL";
    /// <summary><c>BNLDTCH</c>: The BUY side: NLDTCH (meaning not settled; always false). Value: true or false.</summary>
    public const string BuyNldTch = "BNLDTCH";
    /// <summary><c>BTSPRC</c>: The BUY side: the TS price level. Value: a number.</summary>
    public const string BuyTsPrice = "BTSPRC";
    /// <summary><c>BTPMISS</c>: The BUY side: how many TP changes the broker refused. Value: a number.</summary>
    public const string BuyTpMisses = "BTPMISS";
    /// <summary><c>BSLMISS</c>: The BUY side: how many SL changes the broker refused. Value: a number.</summary>
    public const string BuySlMisses = "BSLMISS";
    /// <summary><c>BTSA</c>: The BUY side: the TS amount. Value: a number.</summary>
    public const string BuyTsAmount = "BTSA";
    /// <summary><c>BTPPRC</c>: The BUY side: the TP price. Value: a number.</summary>
    public const string BuyTpPrice = "BTPPRC";
    /// <summary><c>BOSLP</c>: The BUY side: OSLP (meaning not settled). Value: a number.</summary>
    public const string BuyOslp = "BOSLP";
    /// <summary><c>BSLA</c>: The BUY side: the SL amount. Value: a number.</summary>
    public const string BuySlAmount = "BSLA";
    /// <summary><c>BSLPRC</c>: The BUY side: the SL price. Value: a number.</summary>
    public const string BuySlPrice = "BSLPRC";
    /// <summary><c>BCATPRC</c>: The BUY side: the active catastrophe SL price, 0 for none. Value: a number.</summary>
    public const string BuyCatPrice = "BCATPRC";
    /// <summary><c>BCATGEN</c>: The BUY side: the catastrophe SL's generation. Value: a number.</summary>
    public const string BuyCatGeneration = "BCATGEN";
    /// <summary><c>BCATMISS</c>: The BUY side: how many catastrophe SL changes the broker refused. Value: a number.</summary>
    public const string BuyCatMisses = "BCATMISS";
    /// <summary><c>BCATERR</c>: The BUY side: the catastrophe SL's last error. Value: a number.</summary>
    public const string BuyCatError = "BCATERR";
    /// <summary><c>BGRP</c>: The BUY side: the newest trade's group number (CG). Value: a number.</summary>
    public const string BuyGroup = "BGRP";
    /// <summary><c>BLEV</c>: The BUY side: the newest trade's level number (CL). Value: a number.</summary>
    public const string BuyLevel = "BLEV";
    /// <summary><c>BFTIX</c>: The BUY side: the earliest ticket. Value: a number.</summary>
    public const string BuyFirstTicket = "BFTIX";
    /// <summary><c>BFMK</c>: The BUY side: the earliest open time. Value: a number.</summary>
    public const string BuyFirstMark = "BFMK";
    /// <summary><c>BXMK</c>: The BUY side: the newest open time. Value: a number.</summary>
    public const string BuyNewestMark = "BXMK";
    /// <summary><c>SCNT</c>: The SELL side: how many trades the side holds. Value: a number.</summary>
    public const string SellCount = "SCNT";
    /// <summary><c>SFPRC</c>: The SELL side: the first entry's price. Value: a number.</summary>
    public const string SellFirstPrice = "SFPRC";
    /// <summary><c>SXPRC</c>: The SELL side: the newest entry's price. Value: a number.</summary>
    public const string SellNewestPrice = "SXPRC";
    /// <summary><c>SGAVP</c>: The SELL side: the newest group's average price. Value: a number.</summary>
    public const string SellGroupAverage = "SGAVP";
    /// <summary><c>SWAVP</c>: The SELL side: the side's lot-weighted average price. Value: a number.</summary>
    public const string SellWeightedAverage = "SWAVP";
    /// <summary><c>SXPRO</c>: The SELL side: the newest trade's profit. Value: a number.</summary>
    public const string SellNewestProfit = "SXPRO";
    /// <summary><c>STPRO</c>: The SELL side: the whole side's profit. Value: a number.</summary>
    public const string SellBookProfit = "STPRO";
    /// <summary><c>SGPRO</c>: The SELL side: the newest group's profit. Value: a number.</summary>
    public const string SellGroupProfit = "SGPRO";
    /// <summary><c>SCPRO</c>: The SELL side: the contra profit. Value: a number.</summary>
    public const string SellContraProfit = "SCPRO";
    /// <summary><c>SFLOT</c>: The SELL side: the newest group's first lot. Value: a number.</summary>
    public const string SellGroupFirstLot = "SFLOT";
    /// <summary><c>SXLOT</c>: The SELL side: the newest trade's lot. Value: a number.</summary>
    public const string SellNewestLot = "SXLOT";
    /// <summary><c>STLOT</c>: The SELL side: the side's total lots. Value: a number.</summary>
    public const string SellTotalLots = "STLOT";
    /// <summary><c>SGLOT</c>: The SELL side: the newest group's lots. Value: a number.</summary>
    public const string SellGroupLots = "SGLOT";
    /// <summary><c>SHPOS</c>: The SELL side: the sum of the trades in profit. Value: a number.</summary>
    public const string SellProfitSum = "SHPOS";
    /// <summary><c>SHNEG</c>: The SELL side: the sum of the trades in loss. Value: a number.</summary>
    public const string SellLossSum = "SHNEG";
    /// <summary><c>SNLP</c>: The SELL side: the next DCA trigger price. Value: a number.</summary>
    public const string SellNextDcaPrice = "SNLP";
    /// <summary><c>SNLA</c>: The SELL side: NLA (meaning not settled). Value: a number.</summary>
    public const string SellNla = "SNLA";
    /// <summary><c>SNLD</c>: The SELL side: NLD (meaning not settled). Value: a number.</summary>
    public const string SellNld = "SNLD";
    /// <summary><c>SNLDRPL</c>: The SELL side: NLDRPL (meaning not settled; always 0). Value: a number.</summary>
    public const string SellNldRpl = "SNLDRPL";
    /// <summary><c>SNLDTCH</c>: The SELL side: NLDTCH (meaning not settled; always false). Value: true or false.</summary>
    public const string SellNldTch = "SNLDTCH";
    /// <summary><c>STSPRC</c>: The SELL side: the TS price level. Value: a number.</summary>
    public const string SellTsPrice = "STSPRC";
    /// <summary><c>STPMISS</c>: The SELL side: how many TP changes the broker refused. Value: a number.</summary>
    public const string SellTpMisses = "STPMISS";
    /// <summary><c>SSLMISS</c>: The SELL side: how many SL changes the broker refused. Value: a number.</summary>
    public const string SellSlMisses = "SSLMISS";
    /// <summary><c>STSA</c>: The SELL side: the TS amount. Value: a number.</summary>
    public const string SellTsAmount = "STSA";
    /// <summary><c>STPPRC</c>: The SELL side: the TP price. Value: a number.</summary>
    public const string SellTpPrice = "STPPRC";
    /// <summary><c>SOSLP</c>: The SELL side: OSLP (meaning not settled). Value: a number.</summary>
    public const string SellOslp = "SOSLP";
    /// <summary><c>SSLA</c>: The SELL side: the SL amount. Value: a number.</summary>
    public const string SellSlAmount = "SSLA";
    /// <summary><c>SSLPRC</c>: The SELL side: the SL price. Value: a number.</summary>
    public const string SellSlPrice = "SSLPRC";
    /// <summary><c>SCATPRC</c>: The SELL side: the active catastrophe SL price, 0 for none. Value: a number.</summary>
    public const string SellCatPrice = "SCATPRC";
    /// <summary><c>SCATGEN</c>: The SELL side: the catastrophe SL's generation. Value: a number.</summary>
    public const string SellCatGeneration = "SCATGEN";
    /// <summary><c>SCATMISS</c>: The SELL side: how many catastrophe SL changes the broker refused. Value: a number.</summary>
    public const string SellCatMisses = "SCATMISS";
    /// <summary><c>SCATERR</c>: The SELL side: the catastrophe SL's last error. Value: a number.</summary>
    public const string SellCatError = "SCATERR";
    /// <summary><c>SGRP</c>: The SELL side: the newest trade's group number (CG). Value: a number.</summary>
    public const string SellGroup = "SGRP";
    /// <summary><c>SLEV</c>: The SELL side: the newest trade's level number (CL). Value: a number.</summary>
    public const string SellLevel = "SLEV";
    /// <summary><c>SFTIX</c>: The SELL side: the earliest ticket. Value: a number.</summary>
    public const string SellFirstTicket = "SFTIX";
    /// <summary><c>SFMK</c>: The SELL side: the earliest open time. Value: a number.</summary>
    public const string SellFirstMark = "SFMK";
    /// <summary><c>SXMK</c>: The SELL side: the newest open time. Value: a number.</summary>
    public const string SellNewestMark = "SXMK";
    /// <summary><c>BTPA</c>: The BUY side: the TP amount. Value: a number.</summary>
    public const string BuyTpAmount = "BTPA";
    /// <summary><c>SPTA</c>: The SELL side: the TP amount (the EAs spell it SPTA, not STPA). Value: a number.</summary>
    public const string SellTpAmount = "SPTA";

    /// <summary>Every name in this group, in order, for drift checks.</summary>
    public static readonly IReadOnlyList<string> All = Array.AsReadOnly(new[]
    {
        Hash, Symbol, CurrentPrice, BuyCount, BuyFirstPrice, BuyNewestPrice, BuyGroupAverage, BuyWeightedAverage,
        BuyNewestProfit, BuyBookProfit, BuyGroupProfit, BuyContraProfit, BuyGroupFirstLot, BuyNewestLot, BuyTotalLots,
        BuyGroupLots, BuyProfitSum, BuyLossSum, BuyNextDcaPrice, BuyNla, BuyNld, BuyNldRpl, BuyNldTch, BuyTsPrice,
        BuyTpMisses, BuySlMisses, BuyTsAmount, BuyTpPrice, BuyOslp, BuySlAmount, BuySlPrice, BuyCatPrice,
        BuyCatGeneration, BuyCatMisses, BuyCatError, BuyGroup, BuyLevel, BuyFirstTicket, BuyFirstMark, BuyNewestMark,
        SellCount, SellFirstPrice, SellNewestPrice, SellGroupAverage, SellWeightedAverage, SellNewestProfit,
        SellBookProfit, SellGroupProfit, SellContraProfit, SellGroupFirstLot, SellNewestLot, SellTotalLots,
        SellGroupLots, SellProfitSum, SellLossSum, SellNextDcaPrice, SellNla, SellNld, SellNldRpl, SellNldTch,
        SellTsPrice, SellTpMisses, SellSlMisses, SellTsAmount, SellTpPrice, SellOslp, SellSlAmount, SellSlPrice,
        SellCatPrice, SellCatGeneration, SellCatMisses, SellCatError, SellGroup, SellLevel, SellFirstTicket,
        SellFirstMark, SellNewestMark, BuyTpAmount, SellTpAmount
    });
}
