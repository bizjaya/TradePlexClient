"""Hand-kept shared trading enums: string wire keys and fixed storage numbers."""
from __future__ import annotations

from enum import Enum


class _TradingEnum(str, Enum):
    number: int

    def __new__(cls, wire: str, number: int) -> _TradingEnum:
        obj = str.__new__(cls, wire)
        obj._value_ = wire
        obj.number = number
        return obj

    def __str__(self) -> str:
        return str(self.value)


class AMode(_TradingEnum):
    """Shared AMode wire keys and fixed storage values."""

    NONE = ("NONE", 0)
    WDCA = ("WDCA", 1)
    GDCA = ("GDCA", 2)
    GRID = ("GRID", 3)
    CONT = ("CONT", 4)
    FIXD = ("FIXD", 5)
    COPY = ("COPY", 6)
    STRA = ("STRA", 7)
    HOOK = ("HOOK", 8)
    DYNM = ("DYNM", 9)
    MART = ("MART", 10)
    BNDD = ("BNDD", 11)


class TMode(_TradingEnum):
    """Shared TMode wire keys and fixed storage values."""

    NONE = ("NONE", 0)
    AUTO = ("AUTO", 1)
    HYBRID = ("HYBRID", 2)
    MANUAL = ("MANUAL", 3)


class TRDSRC(_TradingEnum):
    """Shared TRDSRC wire keys and fixed storage values."""

    ANY = ("ANY", 1)
    API = ("API", 2)
    TRM = ("TRM", 3)


class FxsStatus(_TradingEnum):
    """Shared FxsStatus wire keys and fixed storage values."""

    NONE = ("NONE", 0)
    READY = ("READY", 1)
    ACTIVE = ("ACTIVE", 2)
    PENDING = ("PENDING", 3)
    OFFLINE = ("OFFLINE", 4)
    PAUSED = ("PAUSED", 5)
    PROBLEM = ("PROBLEM", 6)


class FxsCloseReason(_TradingEnum):
    """Shared FxsCloseReason wire keys and fixed storage values."""

    UNK = ("UNK", 0)
    TP = ("TP", 1)
    SL = ("SL", 2)
    TS = ("TS", 3)
    GTP = ("GTP", 4)
    API = ("API", 5)
    EA = ("EA", 6)
    MAN = ("MAN", 7)
    SO = ("SO", 8)
    RBL = ("RBL", 9)
    DAY = ("DAY", 10)
    ETRAIL = ("ETRAIL", 11)
    BE = ("BE", 12)
