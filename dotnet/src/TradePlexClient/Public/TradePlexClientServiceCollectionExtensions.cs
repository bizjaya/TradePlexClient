using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace TradePlex;

/// <summary>Dependency injection registration for TradePlexClient.</summary>
public static class TradePlexClientServiceCollectionExtensions
{
    /// <summary>
    /// Registers <see cref="TradePlexClient"/> as a typed client of <c>IHttpClientFactory</c> with the configured options. The
    /// factory's HttpClient timeout is lifted so <see cref="TradePlexClientOptions.Timeout"/> governs each attempt.
    /// </summary>
    public static IHttpClientBuilder AddTradePlexClient(this IServiceCollection services, Action<TradePlexClientOptions> configure)
    {
        if (services is null) throw new ArgumentNullException(nameof(services));
        if (configure is null) throw new ArgumentNullException(nameof(configure));
        services.Configure(configure);
        services.AddSingleton(provider => provider.GetRequiredService<IOptions<TradePlexClientOptions>>().Value);
        return services.AddHttpClient<TradePlexClient>((provider, client) =>
        {
            _ = provider.GetRequiredService<IOptions<TradePlexClientOptions>>().Value.ValidatedBaseUri(requireApiKey: true);
            client.Timeout = System.Threading.Timeout.InfiniteTimeSpan;
        });
    }
}
