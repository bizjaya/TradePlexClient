namespace TradePlex.Fxs;

/// <summary>
/// The deposit currency facts. An account's money is in the deposit currency its EA reports; a cent account reports US cents,
/// <see cref="Cent"/>, so 100,000 of it is 1,000 US dollars. Facts only: no conversion rates, no words.
/// </summary>
public static class FxsAccountCurrency
{
    /// <summary>The deposit currency a cent account reports: US cents.</summary>
    public const string Cent = "USC";

    /// <summary>Whether a deposit currency is <see cref="Cent"/>, in any case and with spaces around it ignored.</summary>
    public static bool IsCent(string? currency) => string.Equals(currency?.Trim(), Cent, StringComparison.OrdinalIgnoreCase);
}
