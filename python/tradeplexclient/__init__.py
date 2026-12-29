"""TradePlexClient: the TradePlex API client."""
from __future__ import annotations

from . import fxs_wire
from ._errors import (
    ApiConnectionError,
    ApiResponseError,
    AuthenticationError,
    FinApiError,
    InsufficientCreditsError,
    MissingApiKeyError,
    NotFoundError,
    PermissionDeniedError,
    RateLimitError,
    ServerError,
)
from ._paging import Page, PageInfo
from ._transport import HttpRequest, HttpResponse, StreamResponse, Transport, TransportError, UrllibTransport
from ._version import __version__
from .client import ServiceOptions, TradePlexClient
from .copy import FinWebhook, StreamEvent, verify_signature
from .trading_enums import TRDSRC, AMode, FxsCloseReason, FxsStatus, TMode

__all__ = [
    "fxs_wire",
    "AMode",
    "TMode",
    "TRDSRC",
    "FxsStatus",
    "FxsCloseReason",
    "ApiConnectionError",
    "ApiResponseError",
    "AuthenticationError",
    "FinApiError",
    "TradePlexClient",
    "FinWebhook",
    "HttpRequest",
    "HttpResponse",
    "InsufficientCreditsError",
    "MissingApiKeyError",
    "NotFoundError",
    "Page",
    "PageInfo",
    "PermissionDeniedError",
    "RateLimitError",
    "ServerError",
    "ServiceOptions",
    "StreamEvent",
    "StreamResponse",
    "Transport",
    "TransportError",
    "UrllibTransport",
    "__version__",
    "verify_signature",
]
