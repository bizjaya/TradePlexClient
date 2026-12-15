using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using TradePlex;

if (args.FirstOrDefault() != "--adapter")
{
    Console.WriteLine("Use scripts/conformance.py --language dotnet (dry run by default). This binary is a native SDK adapter.");
    return;
}
var root = Environment.GetEnvironmentVariable("TRADEPLEX_REPO") ?? Directory.GetCurrentDirectory();
var cases = JsonNode.Parse(File.ReadAllText(Path.Combine(root, "scripts/conformance-cases.json")))!.AsArray();
var spec = JsonNode.Parse(File.ReadAllText(Path.Combine(root, "spec/tradeplex-v1.json")))!;
var serializer = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
serializer.Converters.Add(new JsonStringEnumConverter());
var inventory = new Dictionary<string, (string Resource, MethodInfo Method)>();
using (var handler = new Capture())
using (var client = new TradePlexClient(new TradePlexClientOptions("offline") { BaseUrl = "https://offline.invalid", MaxRetries = 0 }, handler))
{
    foreach (var group in Groups(client))
    foreach (var method in group.Value.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
    {
        if (!typeof(Task).IsAssignableFrom(method.ReturnType) && method.Name != "ReadStreamAsync") continue;
        handler.Responder = request =>
        {
            var matches = cases.Where(c => c!["method"]!.GetValue<string>() == request.Method.Method &&
                Regex.IsMatch(request.RequestUri!.AbsolutePath, "^" + Regex.Replace(c["path"]!.GetValue<string>(), @"\{[^}]+\}", "[^/]+") + "$" )).ToArray();
            var exact = matches.Where(c => c!["path"]!.GetValue<string>() == request.RequestUri!.AbsolutePath).ToArray();
            var c = (exact.Length > 0 ? exact : matches).Single()!;
            inventory.Add(c["id"]!.GetValue<string>(), (group.Key, method));
            if (method.Name == "ReadStreamAsync") return Reply(200, "event: ready\ndata: {}\n\n", "text/event-stream");
            var schema = spec["components"]!["schemas"]![c["responseSchema"]!.GetValue<string>()]!["properties"]!["data"]!;
            var type = schema["type"]?.GetValue<string>();
            var data = type == "array" ? "[]" : type == "boolean" ? "true" : "{}";
            return Reply(200, "{\"isOk\":true,\"code\":200,\"data\":" + data + "}");
        };
        var values = method.GetParameters().Select(p => p.ParameterType == typeof(CancellationToken) ? (object)CancellationToken.None
            : p.ParameterType == typeof(string) ? "test" : p.ParameterType == typeof(long) ? (object)1L
            : p.ParameterType == typeof(int) ? (object)1 : p.HasDefaultValue && !p.ParameterType.Name.StartsWith("Cmd") ? p.DefaultValue
            : Activator.CreateInstance(p.ParameterType)).ToArray();
        await Consume(method.Invoke(group.Value, values));
    }
}
if (inventory.Count != 80) throw new Exception("Native inventory must cover all 80 operations");
string? line;
while ((line = Console.ReadLine()) != null)
{
    var output = new JsonObject();
    try
    {
        var input = JsonNode.Parse(line)!;
        var mock = input["mock"]?.GetValue<bool>() == true;
        var c = input["case"]!;
        var id = c["id"]!.GetValue<string>();
        var entry = inventory[id];
        using var forward = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false });
        using var handler = new Capture();
        handler.ResponderAsync = async (request, token) =>
        {
            if (input["missingIdempotency"]?.GetValue<bool>() == true) request.Headers.Remove("Idempotency-Key");
            output["hasIdempotency"] = request.Headers.Contains("Idempotency-Key");
            output["verb"] = request.Method.Method;
            output["path"] = request.RequestUri!.PathAndQuery;
            HttpResponseMessage response;
            if (mock) response = id == "Stream" ? Reply(200, "event: ready\ndata: {}\n\n", "text/event-stream")
                : Reply(input["status"]?.GetValue<int>() ?? 200, input["reply"]!.ToJsonString());
            else response = await forward.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token);
            output["status"] = (int)response.StatusCode;
            if (id == "Stream") output["stream"] = true;
            else output["reply"] = JsonNode.Parse(await response.Content.ReadAsStringAsync(token));
            return response;
        };
        var options = new TradePlexClientOptions(input["badKey"]?.GetValue<bool>() == true ? "invalid-conformance-key" : Environment.GetEnvironmentVariable("TRADEPLEX_API_KEY") ?? "offline")
        { BaseUrl = mock ? "https://offline.invalid" : Environment.GetEnvironmentVariable("TRADEPLEX_BASE_URL")!, MaxRetries = 0, Timeout = TimeSpan.FromSeconds(30) };
        using var client = new TradePlexClient(options, handler);
        var context = input["context"]!;
        var values = entry.Method.GetParameters().Select(p =>
        {
            if (p.ParameterType == typeof(CancellationToken)) return (object?)CancellationToken.None;
            if (p.Name == "idempotencyKey") return input["missingIdempotency"]?.GetValue<bool>() == true ? null : Guid.NewGuid().ToString();
            if (p.ParameterType.Name.StartsWith("Cmd")) return JsonSerializer.Deserialize(input["body"]?.ToJsonString() ?? "{}", p.ParameterType, serializer);
            if (context[p.Name!] is JsonNode value) return JsonSerializer.Deserialize(value.ToJsonString(), p.ParameterType, serializer);
            return p.HasDefaultValue ? p.DefaultValue : throw new Exception("Missing native argument " + p.Name);
        }).ToArray();
        try { await Consume(entry.Method.Invoke(Groups(client)[entry.Resource], values)); output["sdkOk"] = true; }
        catch (Exception error)
        {
            var failure = error is TargetInvocationException invocation ? invocation.InnerException : error;
            output["sdkOk"] = false;
            if (failure is FinApiException apiError)
            {
                output["sdkStatus"] = apiError.StatusCode;
                output["sdkCode"] = JsonSerializer.SerializeToNode(apiError.Code);
                output["sdkErrors"] = JsonSerializer.SerializeToNode(apiError.Errors);
            }
            if (output["status"] == null) output["fatal"] = true;
        }
    }
    catch { output["fatal"] = true; }
    Console.WriteLine(output.ToJsonString());
}
static Dictionary<string, object> Groups(TradePlexClient c) => new() { ["Accounts"] = c.Copy.Accounts, ["Orders"] = c.Copy.Orders, ["Fx"] = c.Copy.Fx, ["Changes"] = c.Copy.Changes, ["Webhooks"] = c.Copy.Webhooks };
static async Task Consume(object? result)
{
    if (result is Task task) await task;
    else if (result is IAsyncEnumerable<FinStreamEvent> stream)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        var consumed = false;
        await foreach (var item in stream.WithCancellation(timeout.Token))
        {
            if (string.IsNullOrEmpty(item.Event) || item.Data is null) throw new Exception("Invalid SSE event");
            consumed = true;
            break;
        }
        if (!consumed) throw new Exception("No SSE event received");
    }
}
static HttpResponseMessage Reply(int status, string body, string mime = "application/json") => new((System.Net.HttpStatusCode)status) { Content = new StringContent(body, Encoding.UTF8, mime) };
sealed class Capture : HttpMessageHandler
{
    public Func<HttpRequestMessage, HttpResponseMessage>? Responder;
    public Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>>? ResponderAsync;
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token) => ResponderAsync?.Invoke(request, token) ?? Task.FromResult(Responder!(request));
}
