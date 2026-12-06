namespace TradePlex;

/// <summary>
/// TradePlex key, host, per-attempt timeout and retry limit. Values are copied at construction.
/// </summary>
public sealed class TradePlexClientOptions
{
    /// <summary>Creates options for the default TradePlex API address.</summary>
    public TradePlexClientOptions() { }

    /// <summary>Creates options with a TradePlex API key.</summary>
    /// <param name="apiKey">The key sent in the X-Api-Key request header.</param>
    public TradePlexClientOptions(string apiKey) => ApiKey = apiKey;

    /// <summary>TradePlex API key sent in the X-Api-Key header. Keep it on the server; never ship it to a browser or an app.</summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>TradePlex's absolute API root. Defaults to the public TradePlex API.</summary>
    public string BaseUrl { get; set; } = "https://api.tradeplex.io";

    /// <summary>
    /// Per-attempt request timeout. Defaults to 30 seconds. When you pass your own <see cref="HttpClient"/>, its
    /// <see cref="HttpClient.Timeout"/> also applies.
    /// </summary>
    public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>Maximum retries after the initial request. Defaults to 3.</summary>
    public int MaxRetries { get; set; } = 3;

    internal TradePlexClientOptions Snapshot() => new()
    {
        ApiKey = ApiKey,
        BaseUrl = BaseUrl,
        Timeout = Timeout,
        MaxRetries = MaxRetries
    };

    internal Uri ValidatedBaseUri(bool requireApiKey = true)
    {
        if (requireApiKey && string.IsNullOrWhiteSpace(ApiKey))
            throw new ArgumentException("An API key is required unless the caller supplies an authenticated HttpClient.", nameof(ApiKey));
        var uri = ValidatedUri(BaseUrl, nameof(BaseUrl));
        if (Timeout <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(Timeout), "Timeout must be positive.");
        if (MaxRetries < 0) throw new ArgumentOutOfRangeException(nameof(MaxRetries), "MaxRetries cannot be negative.");
        return uri;
    }

    private static Uri ValidatedUri(string? baseUrl, string name)
    {
        if (!Uri.TryCreate(baseUrl?.TrimEnd('/') + "/", UriKind.Absolute, out var uri)
            || uri.Scheme is not ("https" or "http") || !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment))
            throw new ArgumentException("BaseUrl must be an absolute HTTP or HTTPS URL without a query or fragment.", name);
        return uri;
    }
}
