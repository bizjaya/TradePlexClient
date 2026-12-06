using System.Net;
using System.Reflection;
using System.Text;
using System.Text.Json;
using TradePlex;
using Xunit;

namespace TradePlex.Tests;

public sealed class SpecConformanceTests
{
    [Fact]
    public async Task EveryHandWrittenMethodMatchesItsOperationAndEveryOperationHasAMethod()
    {
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "tradeplex-v1.json")));
        var spec = doc.RootElement;
        var ops = spec.GetProperty("paths").EnumerateObject().SelectMany(path => path.Value.EnumerateObject()
            .Where(v => new[] { "get", "post", "put", "patch", "delete" }.Contains(v.Name))
            .Select(v => (Path: path.Name, Verb: v.Name.ToUpperInvariant(), Op: v.Value))).ToArray();
        var covered = new HashSet<string>();
        var handler = new Capture();
        using var client = new TradePlexClient(new TradePlexClientOptions("test"), handler);
        object[] groups = [client.Copy.Accounts, client.Copy.Orders, client.Copy.Fx, client.Copy.Changes, client.Copy.Webhooks];
        foreach (var group in groups)
        foreach (var method in group.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            if (!typeof(Task).IsAssignableFrom(method.ReturnType) && method.Name != "ReadStreamAsync") continue;
            var parameters = method.GetParameters();
            var args = parameters.Select(p => p.ParameterType == typeof(CancellationToken) ? (object)CancellationToken.None
                : p.ParameterType == typeof(string) ? "test"
                : p.ParameterType == typeof(long) ? (object)1L
                : p.ParameterType == typeof(int) ? (object)1
                : p.HasDefaultValue && !p.ParameterType.Name.StartsWith("Cmd") ? p.DefaultValue
                : Activator.CreateInstance(p.ParameterType)).ToArray();
            handler.Seen = null;
            handler.Reply = request =>
            {
                var match = ops.Where(op => op.Verb == request.Method.Method && Matches(op.Path, request.RequestUri!.AbsolutePath)).ToArray();
                var exact = match.Where(op => op.Path == request.RequestUri!.AbsolutePath).ToArray();
                var op = Assert.Single(exact.Length > 0 ? exact : match);
                covered.Add(op.Verb + " " + op.Path);
                var body = op.Op.TryGetProperty("requestBody", out var rb) ? Ref(rb.GetProperty("content").GetProperty("application/json").GetProperty("schema")) : null;
                var command = parameters.SingleOrDefault(p => p.ParameterType.Name.StartsWith("Cmd"));
                Assert.Equal(body, command?.ParameterType.Name);
                Assert.Equal(body is not null, request.Content is not null);
                var contents = op.Op.GetProperty("responses").GetProperty("200");
                if (!contents.TryGetProperty("content", out var content) || !content.TryGetProperty("application/json", out var json))
                {
                    Assert.Equal("ReadStreamAsync", method.Name);
                    return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("event: test\ndata: {}\n\n", Encoding.UTF8, "text/event-stream") };
                }
                var envelope = spec.GetProperty("components").GetProperty("schemas").GetProperty(Ref(json.GetProperty("schema"))!);
                var data = envelope.GetProperty("properties").GetProperty("data");
                var returned = method.ReturnType.GetGenericArguments()[0];
                Assert.Equal(TypeName(data), TypeName(returned));
                var payload = data.TryGetProperty("type", out var type) && type.GetString() == "array" ? "[]"
                    : type.ValueKind == JsonValueKind.String && type.GetString() == "boolean" ? "true" : "{}";
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"isOk\":true,\"code\":200,\"data\":" + payload + "}", Encoding.UTF8, "application/json") };
            };
            var result = method.Invoke(group, args);
            if (result is Task task) await task;
            else if (result is IAsyncEnumerable<FinStreamEvent> stream) { await foreach (var _ in stream) { } }
            Assert.NotNull(handler.Seen);
        }
        Assert.Equal(ops.Select(o => o.Verb + " " + o.Path).OrderBy(s => s), covered.OrderBy(s => s));
        Assert.Equal(80, covered.Count);
    }

    static string? Ref(JsonElement schema) => schema.TryGetProperty("$ref", out var r) ? r.GetString()!.Split('/').Last()
        : schema.TryGetProperty("allOf", out var a) ? Ref(a[0]) : null;
    static string TypeName(JsonElement schema) => Ref(schema) ?? (schema.GetProperty("type").GetString() switch
    {
        "array" => "[]" + TypeName(schema.GetProperty("items")), "boolean" => "Boolean", "string" => "String", _ => throw new Exception(schema.ToString())
    });
    static string TypeName(Type type) => type.IsGenericType ? "[]" + TypeName(type.GetGenericArguments()[0]) : type.Name;
    static bool Matches(string template, string path) => System.Text.RegularExpressions.Regex.IsMatch(path,
        "^" + System.Text.RegularExpressions.Regex.Replace(template, @"\{[^}]+\}", "[^/]+") + "$");
    sealed class Capture : HttpMessageHandler
    {
        public HttpRequestMessage? Seen;
        public Func<HttpRequestMessage, HttpResponseMessage> Reply = null!;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        { Seen = request; return Task.FromResult(Reply(request)); }
    }
}
