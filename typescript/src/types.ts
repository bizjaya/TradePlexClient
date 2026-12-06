import type { components } from "./generated/schema.js";

/** All wire DTOs generated from the checked-in TradePlex OpenAPI snapshot. */
export type TradePlexSchemas = components["schemas"];
export type TradePlexDto<K extends keyof TradePlexSchemas> = TradePlexSchemas[K];

/** Extracts the PascalCase payload type from one generated response envelope. */
export type FinResponseData<K extends keyof TradePlexSchemas> =
  TradePlexSchemas[K] extends { data?: infer T } ? NonNullable<T> : never;
