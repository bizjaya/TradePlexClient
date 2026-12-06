import { ChangesResource, AccountsResource, OrdersResource, WebhooksResource, FxResource } from "./resources.js";
import { FinHttpTransport } from "./http-transport.js";
import type { TradePlexClientOptions } from "./options.js";

/**
 * TradePlex public API client. Keep API keys in trusted server-side code.
 */
export class TradePlexClient {
  readonly copy: {
    readonly accounts: AccountsResource;
    readonly orders: OrdersResource;
    readonly fx: FxResource;
    readonly changes: ChangesResource;
    readonly webhooks: WebhooksResource;
  };
  constructor(options: TradePlexClientOptions) {
    const copy = new FinHttpTransport(options);
    this.copy = {
      accounts: new AccountsResource(copy),
      orders: new OrdersResource(copy),
      fx: new FxResource(copy),
      changes: new ChangesResource(copy),
      webhooks: new WebhooksResource(copy),
    };
  }
}
