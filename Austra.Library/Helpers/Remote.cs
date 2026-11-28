using System.Collections.Frozen;
using System.IO;
using System.Net.Http;

namespace Austra.Library;

/// <summary>Encapsulates access to remote resources.</summary>
public static class Remote
{
    /// <summary>
    /// A cached global <see cref="HttpClient"/> instance for making HTTP requests.
    /// </summary>
    private static readonly Lazy<HttpClient> client = new(() => new HttpClient());

    /// <summary>Valid intervals for the Twelve Data API.</summary>
    private static readonly FrozenSet<string> validIntervals = new[]
    {
        "1min", "5min", "15min", "30min", "45min", 
        "1h", "2h", "4h",
        "1day", "1week", "1month"
    }.ToFrozenSet();

    /// <summary>Get a CSV file from a remote service.</summary>
    /// <param name="service">The remote service key.</param>
    /// <param name="symbol">An equity symbol.</param>
    /// <param name="interval">Interval between data points.</param>
    /// <param name="start">The start date.</param>
    /// <param name="end">The end date.</param>
    /// <param name="outputSize">The number of data points to return.</param>
    /// <returns>The Austra CSV instance.</returns>
    /// <exception cref="ArgumentException">When any invalid parameters is provided.</exception>
    public static Csv GetPrices(string service, string symbol, string interval, Date? start, Date? end, int? outputSize)
    {
        if (!"td".Equals(service, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException($"Unknown service: {service}");
        if (start is not null && end is not null && start > end)
            throw new ArgumentException($"Start date {start} cannot be after end date {end}");
        if (!validIntervals.Contains(interval))
            throw new ArgumentException($"Invalid interval: {interval}");
        var apiKey = "b1dcafb43b3b4d21a7eb34274ff64d6f";
        var url = new StringBuilder("https://api.twelvedata.com/time_series?apikey=")
            .Append(apiKey)
            .Append("&symbol=").Append(symbol)
            .Append("&interval=").Append(interval);
        if (start.HasValue)
            url.Append("&start_date=").Append(start.Value.ToString("yyyy-MM-ddTHH:mm:ss"));
        if (end.HasValue)
            url.Append("&end_date=").Append(end.Value.ToString("yyyy-MM-ddTHH:mm:ss"));
        if (outputSize.HasValue && outputSize.Value > 0)
            url.Append("&outputsize=").Append(outputSize.Value);
        url.Append("&format=CSV");
        HttpRequestMessage request = new()
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri(url.ToString()),
        };
        using HttpResponseMessage response = client.Value.Send(request);
        response.EnsureSuccessStatusCode();
        MemoryStream ms = new();
        response.Content.ReadAsStream().CopyTo(ms);
        ms.Position = 0;
        return new Csv(new StreamReader(ms)).WithHeader().WithSeparator(";");
    }

    /// <summary>Get a CSV file from a remote service.</summary>
    /// <param name="service">The remote service key.</param>
    /// <param name="symbol">An equity symbol.</param>
    /// <param name="start">The start date.</param>
    /// <param name="end">The end date.</param>
    /// <returns>The Austra CSV instance.</returns>
    public static Csv GetPrices(string service, string symbol, Date start, Date end)
        => GetPrices(service, symbol, "1day", start, end, null);

    /// <summary>Get a CSV file from a remote service.</summary>
    /// <param name="service">The remote service key.</param>
    /// <param name="symbol">An equity symbol.</param>
    /// <param name="start">The start date.</param>
    /// <returns>The Austra CSV instance.</returns>
    public static Csv GetPrices(string service, string symbol, Date start)
        => GetPrices(service, symbol, "1day", start, null, null);
}
