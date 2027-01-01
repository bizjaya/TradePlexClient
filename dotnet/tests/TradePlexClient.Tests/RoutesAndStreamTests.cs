using System.Net;
using System.Text;
using TradePlex;
using Xunit;

namespace TradePlex.Tests;

public sealed class RoutesAndStreamTests
{
    private const string Ok = "{\"data\":{},\"code\":200,\"isOk\":true}";

    [Fact]
    public void SseParserSkipsCommentsJoinsDataAndNamesUnnamedEvents()
    {
        var parser = new FinSseParser();
        var events = new List<FinStreamEvent>();
        foreach (var line in new[] { ": open", "retry: 5000", "event: orders", "data: {}", "", "data: one", "data:two", "", "event: empty", "" })
            if (parser.Add(line) is { } item) events.Add(item);

        Assert.Equal(2, events.Count);
        Assert.Equal("orders", events[0].Event);
        Assert.Equal("{}", events[0].Data);
        Assert.Equal("message", events[1].Event);
        Assert.Equal("one\ntwo", events[1].Data);
    }

    [Fact]
    public void SseParserDeliversAnEventLeftOpenWhenTheStreamEnds()
    {
        var parser = new FinSseParser();
        Assert.Null(parser.Add("event: pairs"));
        Assert.Null(parser.Add("data: {}"));
        var last = parser.Complete();
        Assert.Equal("pairs", last!.Event);
        Assert.Null(new FinSseParser().Complete());
    }

    [Fact]
    public async Task StreamYieldsEventsAndSendsTheKey()
    {
        var handler = new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(": open\n\nevent: orders\ndata: {}\n\nevent: pairs\ndata: {}\n\n", Encoding.UTF8, "text/event-stream")
        });
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        var names = new List<string>();
        await foreach (var item in fin.Copy.Fx.ReadStreamAsync()) names.Add(item.Event);

        Assert.Equal(new[] { "orders", "pairs" }, names);
        Assert.Equal("https://api.tradeplex.io/v1/fxs/stream", handler.Requests[0].RequestUri!.AbsoluteUri);
        Assert.Equal("test", handler.Requests[0].Headers.GetValues("X-Api-Key").Single());
    }

    [Fact]
    public async Task BrokerSearchUsesTheQueryParameterExpectedByTheApi()
    {
        var handler = new Handler(_ => Json("{\"data\":[],\"code\":200,\"isOk\":true}"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        await fin.Copy.Fx.BrokersAsync("MetaTrader 5", "MT5", true);

        var query = handler.Requests[0].RequestUri!.Query;
        Assert.Contains("query=MetaTrader%205", query, StringComparison.Ordinal);
        Assert.DoesNotContain("Q=", query, StringComparison.Ordinal);
        Assert.Contains("Platform=MT5", query, StringComparison.Ordinal);
        Assert.Contains("DemosOnly=true", query, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AccountSavePreviewsSendPairChoicesOnTheThreePreviewRoutes()
    {
        var handler = new Handler(_ => Json("{\"data\":{},\"code\":200,\"isOk\":true}"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);
        var choices = new[] { new FxsAccountSaveChoice { PRNO = 7, Side = "BUY", Unticked = ["TPP"], Ticked = ["SLP"] } };

        await fin.Copy.Accounts.PreviewSettingsAsync(41, new CmdApiFxsAcctPatch { ConfirmClose = true, PairChoices = choices });
        await fin.Copy.Accounts.PreviewFtrdSettingsAsync(41, new CmdFtrdAutoSettings { ConfirmClose = true, PairChoices = choices });
        await fin.Copy.Accounts.PreviewFtrdRetuneAsync(41, new CmdFtrdRetune { PairChoices = choices });

        Assert.Equal(new[] {
            "https://api.tradeplex.io/v1/fxs/accounts/41/settings/preview",
            "https://api.tradeplex.io/v1/fxs/accounts/41/ftrd-auto/settings/preview",
            "https://api.tradeplex.io/v1/fxs/accounts/41/ftrd/retune/preview",
        }, handler.Requests.Select(request => request.RequestUri!.AbsoluteUri));
        Assert.Contains("\"ConfirmClose\":true", handler.Bodies[0]);
        Assert.Contains("\"PairChoices\"", handler.Bodies[1]);
    }

    [Fact]
    public async Task ActivityCountsUsesTheContractRouteAndFilters()
    {
        var handler = new Handler(_ => Json("{\"data\":{},\"code\":200,\"isOk\":true}"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);
        await fin.Copy.Fx.ActivityCountsAsync(41, "EUR", 30);
        Assert.Equal("https://api.tradeplex.io/v1/fxs/activity/counts?acno=41&search=EUR&days=30",
            handler.Requests.Single().RequestUri!.AbsoluteUri);
    }

    [Fact]
    public async Task SlConfirmationConflictPreservesPairsAndAllowsTheSameCommandToBeConfirmed()
    {
        var calls = 0;
        var handler = new Handler(_ => ++calls == 1
            ? new HttpResponseMessage(HttpStatusCode.Conflict)
            {
                Content = new StringContent("{\"data\":{\"Pairs\":[{\"PRNO\":7,\"SYM\":\"EURUSD\"}]},\"code\":409,\"isOk\":false,\"message\":\"Confirm closing trades.\",\"errors\":[]}", Encoding.UTF8, "application/json")
            }
            : Json("{\"data\":{},\"code\":200,\"isOk\":true}"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);
        var command = new CmdApiFxsAcctPatch { ConfirmClose = false,
            PairChoices = [new FxsAccountSaveChoice { PRNO = 7, Side = "BUY", Unticked = ["TPP"], Ticked = ["SLP"] }] };

        var error = await Assert.ThrowsAsync<FinApiException>(() => fin.Copy.Accounts.PatchSettingsAsync(41, command));
        Assert.Equal(7, error.Data!.Value.GetProperty("Pairs")[0].GetProperty("PRNO").GetInt64());
        command.ConfirmClose = true;
        command.TrPin = "1234";
        await fin.Copy.Accounts.PatchSettingsAsync(41, command);

        Assert.Contains("\"ConfirmClose\":true", handler.Bodies[1]);
        Assert.Contains("\"TrPin\":\"1234\"", handler.Bodies[1]);
        Assert.Contains("\"PairChoices\"", handler.Bodies[1]);
    }

    [Fact]
    public async Task StreamThatCannotOpenIsANetworkError()
    {
        var handler = new Handler(_ => throw new HttpRequestException("refused"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        var error = await Assert.ThrowsAsync<FinApiException>(async () =>
        {
            await foreach (var _ in fin.Copy.Fx.ReadStreamAsync()) { }
        });

        Assert.Equal("network", error.ErrorCode);
        Assert.Equal(0, error.StatusCode);
    }

    [Fact]
    public async Task StreamBrokenMidwayIsANetworkError()
    {
        var handler = new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StreamContent(new BreakingStream(Encoding.UTF8.GetBytes("event: orders\ndata: {}\n\n")))
        });
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        var names = new List<string>();
        var error = await Assert.ThrowsAsync<FinApiException>(async () =>
        {
            await foreach (var item in fin.Copy.Fx.ReadStreamAsync()) names.Add(item.Event);
        });

        Assert.Equal(new[] { "orders" }, names);
        Assert.Equal("network", error.ErrorCode);
    }

    [Fact]
    public async Task CrossAccountListsCarryTheirFilters()
    {
        var handler = new Handler(_ => Json("{\"data\":[],\"code\":200,\"isOk\":true}"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        await fin.Copy.Fx.PairsAsync(new FinFxsListQuery { Acno = 1234567890, Demo = true, ExternalRef = "portfolio-7", Page = new FinPageQuery { PageNo = 2 } });
        await fin.Copy.Fx.OperationsAsync(new FinPageQuery { PageSize = 5 }, 1234567890);
        await fin.Copy.Fx.DcaAsync(1234567890);

        Assert.Equal("https://api.tradeplex.io/v1/fxs/pairs?PageNo=2&acno=1234567890&demo=true&externalRef=portfolio-7", handler.Requests[0].RequestUri!.AbsoluteUri);
        Assert.Equal("https://api.tradeplex.io/v1/fxs/operations?PageSize=5&acno=1234567890", handler.Requests[1].RequestUri!.AbsoluteUri);
        Assert.Equal("https://api.tradeplex.io/v1/fxs/dca?acno=1234567890", handler.Requests[2].RequestUri!.AbsoluteUri);
    }

    [Fact]
    public async Task ApiV04RoutesAndInstrumentMethodsUseTheContractVerbs()
    {
        var handler = new Handler(_ => Json(Ok));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        await fin.Copy.Accounts.PairInstrumentSuggestionsAsync(1234567890, "EURUSD");
        await fin.Copy.Accounts.ConfirmPairInstrumentAsync(1234567890, new CmdFxsPairInstrumentConfirm { BrokerSymbol = "EURUSD" });
        await fin.Copy.Fx.JoinWaitlistAsync(new CmdWaitlistJoin { Kind = "ACCOUNT", Platform = "MT5" });
        await fin.Copy.Accounts.AdoptOpenTradesAsync(1234567890, new CmdApiFxsAdopt { Preview = true });

        Assert.Equal(new[]
        {
            "GET https://api.tradeplex.io/v1/fxs/accounts/1234567890/pairs/instrument-suggestions/EURUSD",
            "PUT https://api.tradeplex.io/v1/fxs/accounts/1234567890/pairs/instrument-confirm",
            "POST https://api.tradeplex.io/v1/fxs/waitlist/join",
            "POST https://api.tradeplex.io/v1/fxs/accounts/1234567890/trade/adopt"
        }, handler.Requests.Select(x => $"{x.Method} {x.RequestUri!.AbsoluteUri}"));
        Assert.All(handler.Requests.Skip(1), request => Assert.False(string.IsNullOrWhiteSpace(request.Headers.GetValues("Idempotency-Key").Single())));
        Assert.Contains("\"Preview\":true", handler.Bodies[3]);
    }

    [Fact]
    public async Task CrossAccountPerformanceReadsEveryAccountUnlessNarrowed()
    {
        var handler = new Handler(_ => Json(Ok));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        await fin.Copy.Fx.PerformanceWindowAsync();
        await fin.Copy.Fx.PerformanceBarsAsync(acno: 1234567890, demo: false);

        Assert.Equal("https://api.tradeplex.io/v1/fxs/performance/window", handler.Requests[0].RequestUri!.AbsoluteUri);
        Assert.Equal("https://api.tradeplex.io/v1/fxs/performance/bars?acno=1234567890&demo=false", handler.Requests[1].RequestUri!.AbsoluteUri);
    }

    [Fact]
    public async Task TradeActionsUseTheirRoutesAndAnIdempotencyKey()
    {
        var handler = new Handler(_ => Json(Ok));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        await fin.Copy.Orders.HedgeAsync(1234567890, new CmdApiFxsHedgeMake { SYM = "EURUSD" });
        await fin.Copy.Orders.ModifyAsync(1234567890, new CmdFxsModify { Ticket = 5 });
        await fin.Copy.Orders.CancelWaitingAsync(1234567890, new CmdFxsCancelWaiting { Oid = 6 });
        await fin.Copy.Orders.AnswerDcaAsync(1234567890, 7, new CmdFxsDcaAnswer { Accept = true });

        var account = "https://api.tradeplex.io/v1/fxs/accounts/1234567890";
        Assert.Equal(new[] { $"{account}/trade/hedge", $"{account}/trade/modify", $"{account}/trade/cancel", $"{account}/dca/7" },
            handler.Requests.Select(x => x.RequestUri!.AbsoluteUri));
        Assert.All(handler.Requests, request =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.False(string.IsNullOrWhiteSpace(request.Headers.GetValues("Idempotency-Key").Single()));
        });
        Assert.Contains("\"Accept\":true", handler.Bodies[3]);
    }

    [Fact]
    public async Task RemoveSendsADeleteWithItsKey()
    {
        var handler = new Handler(_ => Json("{\"data\":{\"OperationId\":\"op-1\"},\"code\":200,\"isOk\":true}"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        var queued = await fin.Copy.Accounts.RemoveAsync(1234567890, idempotencyKey: "remove-once");

        Assert.Equal("op-1", queued.OperationId);
        Assert.Equal(HttpMethod.Delete, handler.Requests[0].Method);
        Assert.Equal("https://api.tradeplex.io/v1/fxs/accounts/1234567890", handler.Requests[0].RequestUri!.AbsoluteUri);
        Assert.Equal("remove-once", handler.Requests[0].Headers.GetValues("Idempotency-Key").Single());
    }

    [Fact]
    public async Task StrategyRoutesPreviewApplyAndEdit()
    {
        var handler = new Handler(request => Json(request.Method == HttpMethod.Get ? "{\"data\":[],\"code\":200,\"isOk\":true}" : Ok));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        var choices = new[] { new FxsAccountSaveChoice { PRNO = 7, Side = "BUY", Unticked = ["TPP"], Ticked = ["SLP"] } };
        await fin.Copy.Accounts.PreviewStrategyAsync(1234567890,
            new CmdApiFxsStgApply { ISNO = 42, PairChoices = choices });
        await fin.Copy.Accounts.ApplyStrategyAsync(1234567890,
            new CmdApiFxsStgApply { ISNO = 42, PairChoices = choices });
        await fin.Copy.Fx.MakeStrategyAsync(new CmdFxsStgMake { StratName = "Mine" });
        await fin.Copy.Fx.PatchStrategyAsync(42, new CmdFxsStgPatch { StratName = "Renamed" });
        await fin.Copy.Fx.StrategiesAsync();

        var uris = handler.Requests.Select(x => $"{x.Method} {x.RequestUri!.AbsoluteUri}").ToArray();
        Assert.Equal(new[]
        {
            "POST https://api.tradeplex.io/v1/fxs/accounts/1234567890/strategy/preview",
            "POST https://api.tradeplex.io/v1/fxs/accounts/1234567890/strategy/apply",
            "POST https://api.tradeplex.io/v1/fxs/strategies",
            "PATCH https://api.tradeplex.io/v1/fxs/strategies/42",
            "GET https://api.tradeplex.io/v1/fxs/strategies"
        }, uris);
        Assert.Contains("\"ISNO\":42", handler.Bodies[1]);
        Assert.Contains("\"PairChoices\"", handler.Bodies[0]);
        Assert.Contains("\"PairChoices\"", handler.Bodies[1]);
    }

    [Fact]
    public async Task DeleteStrategyReadsTheBooleanReply()
    {
        var handler = new Handler(_ => Json("{\"data\":true,\"code\":200,\"isOk\":true}"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        Assert.True(await fin.Copy.Fx.DeleteStrategyAsync(42));
        Assert.Equal(HttpMethod.Delete, handler.Requests[0].Method);
    }

    [Fact]
    public async Task PartnerPoolReadingReadsOneSymbolAndItsStatus()
    {
        var handler = new Handler(_ => Json("{\"data\":{\"Status\":\"Fresh\",\"Reading\":{\"SYM6\":\"XAUUSD\",\"Bull\":62,\"Bear\":25,\"None\":13," +
            "\"Fresh\":true},\"ValidUntil\":\"2026-12-29T10:00:00Z\"},\"code\":200,\"isOk\":true}"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        var view = await fin.Copy.Fx.ReadingViewAsync(" xauusd ");

        Assert.Equal("GET https://api.tradeplex.io/v1/fxs/readings/view?SYM6=XAUUSD", $"{handler.Requests[0].Method} {handler.Requests[0].RequestUri!.AbsoluteUri}");
        Assert.Equal(PlexReadingStatus.Fresh, view.Status);
        Assert.Equal(62, view.Reading!.Bull);
        Assert.Equal(new DateTimeOffset(2026, 12, 29, 10, 0, 0, TimeSpan.Zero), view.ValidUntil);
        await Assert.ThrowsAsync<ArgumentException>(() => fin.Copy.Fx.ReadingViewAsync(" "));
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task PartnerPoolReadingWithoutAReadingSaysWhy()
    {
        var handler = new Handler(_ => Json("{\"data\":{\"Status\":\"Missing\",\"Reading\":null,\"ValidUntil\":null},\"code\":200,\"isOk\":true}"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        var view = await fin.Copy.Fx.ReadingViewAsync("EURUSD");

        Assert.Equal(PlexReadingStatus.Missing, view.Status);
        Assert.Null(view.Reading);
        Assert.Null(view.ValidUntil);
    }

    [Fact]
    public async Task PartnerWatchListIsReadAndReplacedWithAnIdempotencyKey()
    {
        var handler = new Handler(_ => Json("{\"data\":{\"Symbols\":[\"XAUUSD\",\"EURUSD\"],\"Cap\":50},\"code\":200,\"isOk\":true}"));
        using var fin = new TradePlexClient(new TradePlexClientOptions("test"), handler);

        var watch = await fin.Copy.Fx.WatchListAsync();
        await fin.Copy.Fx.WatchEditAsync(new CmdPoolWatchEdit { Symbols = ["XAUUSD", "EURUSD"] }, idempotencyKey: "watch-once");

        Assert.Equal(new[] { "XAUUSD", "EURUSD" }, watch.Symbols);
        Assert.Equal(50, watch.Cap);
        Assert.Equal(new[]
        {
            "GET https://api.tradeplex.io/v1/fxs/readings/watch",
            "PUT https://api.tradeplex.io/v1/fxs/readings/watch"
        }, handler.Requests.Select(x => $"{x.Method} {x.RequestUri!.AbsoluteUri}"));
        Assert.Equal("watch-once", handler.Requests[1].Headers.GetValues("Idempotency-Key").Single());
        Assert.Contains("\"Symbols\":[\"XAUUSD\",\"EURUSD\"]", handler.Bodies[1]);
    }

    private static HttpResponseMessage Json(string body) =>
        new(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };

    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = [];
        public List<string?> Bodies { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            Bodies.Add(request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken));
            return respond(request);
        }
    }

    /// <summary>Returns its bytes, then fails the next read as a dropped connection would.</summary>
    private sealed class BreakingStream(byte[] first) : Stream
    {
        private int _position;
        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => false;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public override void Flush() { }
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();
        public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

        public override int Read(byte[] buffer, int offset, int count)
        {
            if (_position >= first.Length) throw new IOException("The connection was reset.");
            var length = Math.Min(count, first.Length - _position);
            Array.Copy(first, _position, buffer, offset, length);
            _position += length;
            return length;
        }

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) =>
            Task.FromResult(Read(buffer, offset, count));

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            if (_position >= first.Length) throw new IOException("The connection was reset.");
            var length = Math.Min(buffer.Length, first.Length - _position);
            first.AsMemory(_position, length).CopyTo(buffer);
            _position += length;
            return new ValueTask<int>(length);
        }
    }
}
