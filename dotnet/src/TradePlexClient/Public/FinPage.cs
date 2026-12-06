using TradePlex;

namespace TradePlex;

/// <summary>A page returned by a TradePlex list endpoint.</summary>
public sealed class FinPage<T>
{
    /// <summary>Rows in this page.</summary>
    public IReadOnlyList<T> Items { get; }
    /// <summary>Paging counts and current page.</summary>
    public ResPage? Paging { get; }
    /// <summary>TradePlex response code.</summary>
    public int Code { get; }
    /// <summary>Whether TradePlex accepted the request.</summary>
    public bool IsOk { get; }
    /// <summary>Optional TradePlex response message.</summary>
    public string? Message { get; }
    /// <summary>Validation or service errors returned by TradePlex.</summary>
    public IReadOnlyList<string> Errors { get; }
    /// <summary>Optional TradePlex response checksum.</summary>
    public string? Chksum { get; }

    internal FinPage(IReadOnlyList<T>? items, ResPage? paging, int code, bool isOk, string? message,
        IReadOnlyList<string>? errors, string? chksum)
    {
        Items = items ?? Array.Empty<T>();
        Paging = paging;
        Code = code;
        IsOk = isOk;
        Message = message;
        Errors = errors ?? Array.Empty<string>();
        Chksum = chksum;
    }
}

/// <summary>Paging and search inputs for TradePlex lists.</summary>
public sealed class FinPageQuery
{
    /// <summary>Requested page number.</summary>
    public int? PageNo { get; set; }
    /// <summary>Maximum rows to return.</summary>
    public int? PageSize { get; set; }
    /// <summary>Search across the endpoint's searchable fields.</summary>
    public string? Search { get; set; }
    /// <summary>Sort clauses in the TradePlex page-query format.</summary>
    public IReadOnlyList<IReadOnlyList<string>>? SortBy { get; set; }
    /// <summary>Field/operator/value clauses in the TradePlex page-query format.</summary>
    public IReadOnlyList<IReadOnlyList<string>>? SrchBy { get; set; }
    /// <summary>Optional response fields requested by the endpoint.</summary>
    public IReadOnlyList<string>? Include { get; set; }

    internal string ToQueryString()
    {
        var pairs = new List<string>();
        Add("PageNo", PageNo?.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Add("PageSize", PageSize?.ToString(System.Globalization.CultureInfo.InvariantCulture));
        Add("search", Search);
        AddMany("SortBy", SortBy);
        AddMany("SrchBy", SrchBy);
        if (Include is not null) foreach (var include in Include) Add("Include", include);
        return pairs.Count == 0 ? "" : "?" + string.Join("&", pairs);

        void Add(string key, string? value)
        {
            if (value is not null) pairs.Add(Uri.EscapeDataString(key) + "=" + Uri.EscapeDataString(value));
        }

        void AddMany(string key, IReadOnlyList<IReadOnlyList<string>>? values)
        {
            if (values is null) return;
            for (var i = 0; i < values.Count; i++)
            for (var j = 0; j < values[i].Count; j++)
                Add($"{key}[{i}][{j}]", values[i][j]);
        }
    }
}
