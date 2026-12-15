using System.Text.Json;
using TradePlex;

var mode = args.FirstOrDefault() ?? "--read-only";
var key = Environment.GetEnvironmentVariable("TRADEPLEX_API_KEY");
var baseUrl = Environment.GetEnvironmentVariable("TRADEPLEX_BASE_URL");
var acnoText = Environment.GetEnvironmentVariable("TRADEPLEX_DEMO_ACNO");
if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(baseUrl) || !long.TryParse(acnoText, out var acno))
{
    Console.WriteLine("SKIP: set TRADEPLEX_BASE_URL, TRADEPLEX_API_KEY, TRADEPLEX_DEMO_ACNO.");
    return;
}
using var client = new TradePlexClient(new TradePlexClientOptions(key) { BaseUrl = baseUrl });
var account = await client.Copy.Accounts.GetAsync(acno);
if (mode == "--write")
{
    if (Environment.GetEnvironmentVariable("TRADEPLEX_ALLOW_DEMO_WRITES") != "1") throw new InvalidOperationException("Writes require TRADEPLEX_ALLOW_DEMO_WRITES=1.");
    if (account.Fleet?.Account?.Kind != TermAccountKind.Demo) throw new InvalidOperationException("Refusing writes: account read did not report Kind=Demo.");
    throw new NotSupportedException("Write scenarios need account-specific trade payloads and settings snapshots; no write is sent by this runner yet.");
}
if (mode != "--read-only") throw new ArgumentException("Use --read-only or --write.");
var accounts = await client.Copy.Accounts.ListAsync(new FinPageQuery { PageNo = 1, PageSize = 10 });
var settings = await client.Copy.Accounts.GetSettingsAsync(acno);
var ftrd = await client.Copy.Accounts.GetFtrdAsync(acno);
var pairs = await client.Copy.Accounts.ListPairsAsync(acno, new FinPageQuery { PageNo = 1, PageSize = 10 });
var orders = await client.Copy.Accounts.OrdersAsync(acno, new FinPageQuery { PageNo = 1, PageSize = 10 });
var history = await client.Copy.Accounts.HistoryAsync(acno, new FinPageQuery { PageNo = 1, PageSize = 10 });
var dca = await client.Copy.Accounts.DcaQueueAsync(acno);
var perf = await client.Copy.Accounts.PerformanceWindowAsync(acno);
var symbols = await client.Copy.Accounts.SymbolsAsync(acno);
var checks = new Dictionary<string, bool>
{
    ["account"] = account is not null, ["accounts page"] = accounts.Items is not null,
    ["settings"] = settings is not null, ["FinTrader"] = ftrd is not null,
    ["pairs page"] = pairs.Items is not null, ["orders page"] = orders.Items is not null,
    ["history page"] = history.Items is not null, ["DCA queue"] = dca is not null,
    ["performance window"] = perf is not null, ["symbol catalog"] = symbols is not null
};
foreach (var check in checks) Console.WriteLine($"{(check.Value ? "PASS" : "FAIL")}: {check.Key}");
if (checks.Values.Any(ok => !ok)) Environment.ExitCode = 1;
