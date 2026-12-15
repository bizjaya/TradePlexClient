using System.Text.Json.Serialization;

namespace TradePlex;

// Hand-kept shared trading enums. Fixed numbers are also checked against spec/ at release.

/// <summary>Shared AMode wire keys and fixed storage values.</summary>
[JsonConverter(typeof(FinTolerantEnumConverter<AMode>))]
public enum AMode : byte
{
    /// <summary>NONE.</summary>
    NONE = 0,
    /// <summary>WDCA.</summary>
    WDCA = 1,
    /// <summary>GDCA.</summary>
    GDCA = 2,
    /// <summary>GRID.</summary>
    GRID = 3,
    /// <summary>CONT.</summary>
    CONT = 4,
    /// <summary>FIXD.</summary>
    FIXD = 5,
    /// <summary>COPY.</summary>
    COPY = 6,
    /// <summary>STRA.</summary>
    STRA = 7,
    /// <summary>HOOK.</summary>
    HOOK = 8,
    /// <summary>DYNM.</summary>
    DYNM = 9,
    /// <summary>MART: FinQuest's spot martingale recovery (DAX and EQT only); TradePlex refuses it.</summary>
    MART = 10,
    /// <summary>BNDD: bounded ladder, three equal-lot legs per side; demo accounts only, EA 2.54 or later.</summary>
    BNDD = 11,
}

/// <summary>Shared TMode wire keys and fixed storage values.</summary>
[JsonConverter(typeof(FinTolerantEnumConverter<TMode>))]
public enum TMode : byte
{
    /// <summary>NONE.</summary>
    NONE = 0,
    /// <summary>AUTO.</summary>
    AUTO = 1,
    /// <summary>HYBRID.</summary>
    HYBRID = 2,
    /// <summary>MANUAL.</summary>
    MANUAL = 3,
}

/// <summary>Shared TRDSRC wire keys and fixed storage values.</summary>
[JsonConverter(typeof(FinTolerantEnumConverter<TRDSRC>))]
public enum TRDSRC
{
    /// <summary>ANY.</summary>
    ANY = 1,
    /// <summary>API.</summary>
    API = 2,
    /// <summary>TRM.</summary>
    TRM = 3,
}

/// <summary>Shared FxsStatus wire keys and fixed storage values.</summary>
[JsonConverter(typeof(FinTolerantEnumConverter<FxsStatus>))]
public enum FxsStatus : byte
{
    /// <summary>NONE.</summary>
    NONE = 0,
    /// <summary>READY.</summary>
    READY = 1,
    /// <summary>ACTIVE.</summary>
    ACTIVE = 2,
    /// <summary>PENDING.</summary>
    PENDING = 3,
    /// <summary>OFFLINE.</summary>
    OFFLINE = 4,
    /// <summary>PAUSED.</summary>
    PAUSED = 5,
    /// <summary>PROBLEM.</summary>
    PROBLEM = 6,
}

/// <summary>Shared FxsCloseReason wire keys and fixed storage values.</summary>
[JsonConverter(typeof(FinTolerantEnumConverter<FxsCloseReason>))]
public enum FxsCloseReason
{
    /// <summary>UNK.</summary>
    UNK = 0,
    /// <summary>TP.</summary>
    TP = 1,
    /// <summary>SL.</summary>
    SL = 2,
    /// <summary>TS.</summary>
    TS = 3,
    /// <summary>GTP.</summary>
    GTP = 4,
    /// <summary>API.</summary>
    API = 5,
    /// <summary>EA.</summary>
    EA = 6,
    /// <summary>MAN.</summary>
    MAN = 7,
    /// <summary>SO.</summary>
    SO = 8,
    /// <summary>RBL.</summary>
    RBL = 9,
    /// <summary>DAY.</summary>
    DAY = 10,
    /// <summary>ETRAIL.</summary>
    ETRAIL = 11,
    /// <summary>BE: the break-even SL closed it.</summary>
    BE = 12,
}
