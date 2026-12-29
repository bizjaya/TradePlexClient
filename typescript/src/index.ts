export { TradePlexClient } from "./client.js";
export { FinApiError, type FinApiErrorDetails, type FinErrorCode } from "./api-error.js";
export { readAllChanges, readChangePages, type FinChangeFeedPage } from "./change-feed.js";
export { FinHttpTransport, type FinCallInput, type FinPage, type FinPageInfo, type FinServiceConfig } from "./http-transport.js";
export type { FinStreamEvent } from "./sse.js";
export { AccountsResource, ChangesResource, FxResource, OrdersResource, WebhooksResource,
  type FinFxsListQuery, type FinFxsPerformanceQuery, type FinPageQuery, type FinPerformanceQuery } from "./resources.js";
export type { TradePlexClientOptions, FinRequestOptions } from "./options.js";
export type { TradePlexDto, TradePlexSchemas, FinResponseData } from "./types.js";
export type { components, operations, paths } from "./generated/schema.js";

export { AMode, TMode, TRDSRC, FxsStatus, FxsCloseReason, TradingEnumValues } from "./trading-enums.js";
export * as FxsWire from "./fxs-wire.js";
