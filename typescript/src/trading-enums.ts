// Hand-kept shared trading enums. Wire values are strings; storage values are fixed below.

export const AMode = {
  NONE: "NONE",
  WDCA: "WDCA",
  GDCA: "GDCA",
  GRID: "GRID",
  CONT: "CONT",
  FIXD: "FIXD",
  COPY: "COPY",
  STRA: "STRA",
  HOOK: "HOOK",
  DYNM: "DYNM",
  MART: "MART",
  BNDD: "BNDD",
} as const;
export type AMode = typeof AMode[keyof typeof AMode];

export const TMode = {
  NONE: "NONE",
  AUTO: "AUTO",
  HYBRID: "HYBRID",
  MANUAL: "MANUAL",
} as const;
export type TMode = typeof TMode[keyof typeof TMode];

export const TRDSRC = {
  ANY: "ANY",
  API: "API",
  TRM: "TRM",
} as const;
export type TRDSRC = typeof TRDSRC[keyof typeof TRDSRC];

export const FxsStatus = {
  NONE: "NONE",
  READY: "READY",
  ACTIVE: "ACTIVE",
  PENDING: "PENDING",
  OFFLINE: "OFFLINE",
  PAUSED: "PAUSED",
  PROBLEM: "PROBLEM",
} as const;
export type FxsStatus = typeof FxsStatus[keyof typeof FxsStatus];

export const FxsCloseReason = {
  UNK: "UNK",
  TP: "TP",
  SL: "SL",
  TS: "TS",
  GTP: "GTP",
  API: "API",
  EA: "EA",
  MAN: "MAN",
  SO: "SO",
  RBL: "RBL",
  DAY: "DAY",
  ETRAIL: "ETRAIL",
  BE: "BE",
} as const;
export type FxsCloseReason = typeof FxsCloseReason[keyof typeof FxsCloseReason];

export const TradingEnumValues = {
  AMode: {
    NONE: 0,
    WDCA: 1,
    GDCA: 2,
    GRID: 3,
    CONT: 4,
    FIXD: 5,
    COPY: 6,
    STRA: 7,
    HOOK: 8,
    DYNM: 9,
    MART: 10,
    BNDD: 11,
  },
  TMode: {
    NONE: 0,
    AUTO: 1,
    HYBRID: 2,
    MANUAL: 3,
  },
  TRDSRC: {
    ANY: 1,
    API: 2,
    TRM: 3,
  },
  FxsStatus: {
    NONE: 0,
    READY: 1,
    ACTIVE: 2,
    PENDING: 3,
    OFFLINE: 4,
    PAUSED: 5,
    PROBLEM: 6,
  },
  FxsCloseReason: {
    UNK: 0,
    TP: 1,
    SL: 2,
    TS: 3,
    GTP: 4,
    API: 5,
    EA: 6,
    MAN: 7,
    SO: 8,
    RBL: 9,
    DAY: 10,
    ETRAIL: 11,
    BE: 12,
  },
} as const;
