using System.Globalization;
using System.Text.Json;
namespace TradePlex;

/// <summary>Reads only the published alert formats. No model, network or Telegram free-text fallback.</summary>
public static class TradingViewSignalReader
{
    public const string KindNotRead = "NOT_READ", KindSignal = "SIGNAL", KindClose = "CLOSE";
    public const string ModeMarket = "Market", ModeLimit = "Limit", ModeStop = "Stop";
    /// <summary>The <see cref="TradingViewSignalRead.SizeKind"/> values: no size, a quantity (lots, coins or shares) or a money amount.</summary>
    public const string SizeNone = "NONE", SizeQuantity = "QUANTITY", SizeMoney = "MONEY";
    public static TradingViewSignalRead Read(string text, DateTime receivedAt, long messageId = 1, string legacyStopUnits = "Pips")
    {
        var read = new TradingViewSignalRead { Text = text, DateUtc = receivedAt, MessageId = messageId };
        var fields = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        bool Add(string key, string value) { if (fields.ContainsKey(key)) return false; fields.Add(key, value); return true; }
        var unsupported = new List<string>();
        var ignored = new List<string>();
        var pine = false;
        var remainingNames = 5;
        string Names(IEnumerable<string> names)
        {
            var safe = names.Where(x => x.Length is > 0 and <= 24 && x.All(c => c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '_')).Distinct(StringComparer.OrdinalIgnoreCase).Take(remainingNames).ToArray();
            remainingNames -= safe.Length;
            return string.Join(", ", safe);
        }
        TradingViewSignalRead No(string why) { read.Kind = KindNotRead; read.Reason = why; return read; }
        if (string.IsNullOrWhiteSpace(text)) return No("The alert has no text.");
        try
        {
            var body = text.Trim();
            if (body.StartsWith("{"))
            {
                using var json = JsonDocument.Parse(body, new JsonDocumentOptions { MaxDepth = 4 });
                if (json.RootElement.ValueKind != JsonValueKind.Object) return No("TVSIG JSON must be one object.");
                foreach (var property in json.RootElement.EnumerateObject())
                {
                    if (property.Value.ValueKind is not (JsonValueKind.String or JsonValueKind.Number))
                        return No("Every TVSIG field must be text or a number.");
                    if (!Add(property.Name, property.Value.ToString())) return No("The alert repeats a TVSIG key.");
                }
                if (fields.TryGetValue("format", out var format) && !format.Equals("TVSIG v1", StringComparison.OrdinalIgnoreCase))
                    return No("Only TVSIG v1 JSON is supported.");
            }
            else if (body.StartsWith("TVSIG v1", StringComparison.OrdinalIgnoreCase))
            {
                var lines = body.Replace("\r", "").Split('\n');
                if (!lines[0].Equals("TVSIG v1", StringComparison.OrdinalIgnoreCase)) return No("Use the TVSIG v1 header on its own line.");
                foreach (var line in lines.Skip(1).Where(x => !string.IsNullOrWhiteSpace(x)))
                {
                    var colon = line.IndexOf(':');
                    if (colon <= 0) return No("Every TVSIG field needs a key: value line.");
                    if (!Add(line.Substring(0, colon).Trim(), line.Substring(colon + 1).Trim())) return No("The alert repeats a TVSIG key.");
                }
            }
            else
            {
                var parts = body.Split(',').Select(x => x.Trim()).ToArray();
                if (parts.Length < 3 || parts.Any(x => x.Contains('\n'))) return No("Use TVSIG v1 lines, a TVSIG JSON object, or one PineConnector comma line.");
                pine = true;
                // The licence is deliberately ignored: only the address authenticates an alert.
                fields["action"] = parts[1]; fields["symbol"] = parts[2];
                foreach (var option in parts.Skip(3))
                {
                    var equals = option.IndexOf('=');
                    var key = equals > 0 ? option.Substring(0, equals).Trim() : option;
                    var lower = key.ToLowerInvariant();
                    if (lower is "sl" or "tp" or "sl_pips" or "sl_price" or "sl_pct" or "tp_pips" or "tp_price" or "tp_pct" or "id" or "time" or "risk" or "vol_lots" or "vol_dollar" or "amount")
                    {
                        if (equals < 1 || !Add(key, option.Substring(equals + 1).Trim())) return No("A PineConnector option is malformed or repeated.");
                    }
                    else if (lower is "vol_pct_bal_loss" or "vol_pct_eq_loss" or "vol_pct_bal_margin") ignored.Add(key);
                    else unsupported.Add(key);
                }
            }
            string Get(params string[] names) => names.Select(n => fields.ContainsKey(n) ? fields[n] : null).FirstOrDefault(v => !string.IsNullOrWhiteSpace(v))?.Trim() ?? "";
            foreach (var key in fields.Keys)
                if (key.ToLowerInvariant() is not ("format" or "symbol" or "ticker" or "direction" or "side" or "action" or "mode" or "type" or "entry" or "price" or "sl" or "lot" or "volume" or "tp" or "tp1" or "tp2" or "tp3" or "tp4" or "tp5" or "time" or "id" or "sl_pips" or "sl_price" or "sl_pct" or "tp_pips" or "tp_price" or "tp_pct" or "amount" or "cash") && !(pine && (key.ToLowerInvariant() is "risk" or "vol_lots" or "vol_dollar"))) unsupported.Add(key);
            read.Note = ignored.Count == 0 ? "" : "Not used: " + Names(ignored) + ". Percent sizing is not used; the bot's own size settings apply.";
            if (unsupported.Count > 0)
            {
                var names = Names(unsupported);
                read.Note += (read.Note.Length == 0 ? "" : " ") + (names.Length == 0 ? "Unsupported options." : "Unsupported options: " + names + ".");
                if (pine || unsupported.Any(x => x.StartsWith("sl", StringComparison.OrdinalIgnoreCase) || x.StartsWith("tp", StringComparison.OrdinalIgnoreCase) || x.StartsWith("vol", StringComparison.OrdinalIgnoreCase)))
                    return No("The alert uses an unsupported option; no trade was opened.");
            }
            read.AlertId = Get("id");
            if (read.AlertId.Length > 256) return No("The alert id must be at most 256 characters.");
            read.Symbol = Get("symbol", "ticker").ToUpperInvariant();
            if (read.Symbol.Length is < 1 or > 40 || !read.Symbol.All(c => c is >= 'A' and <= 'Z' or >= 'a' and <= 'z' or >= '0' and <= '9' or '.' or '_' or '/' or ':' or '-')) return No("The alert needs a valid symbol.");
            read.SymbolCandidates = [read.Symbol];
            var time = Get("time");
            if (time.Length > 0)
            {
                if (long.TryParse(time, out var unix))
                    read.DateUtc = unix > 10_000_000_000 ? DateTimeOffset.FromUnixTimeMilliseconds(unix).UtcDateTime : DateTimeOffset.FromUnixTimeSeconds(unix).UtcDateTime;
                else if (DateTimeOffset.TryParse(time, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var at)) read.DateUtc = at.UtcDateTime;
                else return No("The alert time must be an ISO UTC time or Unix timestamp.");
            }
            var action = Get("action", "direction", "side").ToLowerInvariant();
            read.Side = action switch { "buy" or "long" or "closelong" => "BUY", "sell" or "short" or "closeshort" => "SELL", _ => "" };
            if (action is "closelong" or "closeshort" or "closelongshort")
            { read.Kind = KindClose; read.Reason = "Close only this route's own trades."; return read; }
            if (read.Side.Length == 0) return No("The action is not supported; use buy, sell, closelong, closeshort or closelongshort.");
            read.Mode = Get("mode", "type").ToLowerInvariant() switch
            { "" or "market" => ModeMarket, "limit" => ModeLimit, "stop" => ModeStop, _ => "" };
            if (read.Mode.Length == 0) return No("Use market, limit or stop for the entry mode.");
            decimal? Price(string raw)
            {
                if (raw.Length == 0) return null;
                if (!decimal.TryParse(raw, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number) || number <= 0)
                    throw new FormatException("Prices and lots must be positive numbers, without units.");
                return number;
            }
            var quantityKeys = (pine ? new[] { "risk", "vol_lots" } : new[] { "lot", "volume" }).Where(fields.ContainsKey).ToArray();
            var moneyKeys = new[] { "amount", "cash", "vol_dollar" }.Where(fields.ContainsKey).ToArray();
            var sizeKeys = quantityKeys.Concat(moneyKeys).ToArray();
            // Stricter than before 0.27.0: a lot with a money amount, or a size that is not a positive number, refuses the whole alert.
            if (sizeKeys.Length > 1) return No("Use only one alert size field.");
            if (sizeKeys.Length == 1)
            {
                if (Price(Get(sizeKeys)) is not { } size) return No("The alert size must be a positive number.");
                read.Size = size; read.SizeKey = sizeKeys[0]; read.SizeKind = quantityKeys.Length == 1 ? SizeQuantity : SizeMoney;
            }
            read.EntryFrom = Price(Get("entry", "price"));
            (decimal? Value, string Units) Stop(string prefix)
            {
                var keys = new[] { prefix + "_pips", prefix + "_price", prefix + "_pct" }.Where(k => fields.ContainsKey(k)).ToArray();
                if (keys.Length > 1) throw new FormatException("Use only one explicit unit for each SL and TP.");
                if (keys.Length == 1) return (Price(Get(keys[0])), keys[0].EndsWith("_pips") ? "Pips" : keys[0].EndsWith("_pct") ? "Percent" : "Price");
                return (Price(Get(prefix)), pine ? TradingViewRules.LegacyUnits(legacyStopUnits) : "Price");
            }
            var stop = Stop("sl"); var target = Stop("tp");
            read.SL = stop.Value; read.SlUnits = stop.Units; read.TpUnits = target.Units;
            if (target.Value is { } primaryTp) read.TPs.Add(primaryTp);
            foreach (var key in new[] { "tp1", "tp2", "tp3", "tp4", "tp5" })
                if (Price(Get(key)) is { } tp && !read.TPs.Contains(tp)) read.TPs.Add(tp);
            if (read.Mode != ModeMarket && read.EntryFrom is null) return No("A limit or stop needs an entry price.");
            if (read.SlUnits == "Price" && read.TpUnits == "Price" && read.TPs.Count > 0 && (read.EntryFrom is not null || read.SL is not null)
                && LevelProblem(read.Side, read.EntryFrom, read.SL, read.TPs)) return No("The SL or TP is on the wrong side of the entry.");
            read.Kind = KindSignal; read.Reason = "Read TradingView alert.";
            return read;
        }
        catch (JsonException) { return No("The TVSIG JSON is not a valid object."); }
        catch (Exception ex) when (ex is FormatException or ArgumentOutOfRangeException) { return No(ex is FormatException ? ex.Message : "The alert time is outside the supported range."); }
    }

    /// <summary>True when the SL or a TP sits on the wrong side. With an entry, the SL and every TP are checked against it;
    /// with no entry (a market alert), every TP is checked against the SL. TradePlex's Telegram reader has the same rule.</summary>
    private static bool LevelProblem(string side, decimal? entry, decimal? sl, IReadOnlyList<decimal> tps)
    {
        var buy = side == "BUY";
        if (entry is > 0)
        {
            var e = entry.Value;
            return sl is > 0 && (buy ? sl >= e : sl <= e) || tps.Any(tp => buy ? tp <= e : tp >= e);
        }
        if (sl is not > 0) return false; // Nothing to check against: a missing SL is left to the route (the caller skips this case).
        var stop = sl.Value;
        return tps.Any(tp => buy ? tp <= stop : tp >= stop);
    }
}
