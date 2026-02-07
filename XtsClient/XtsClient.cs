using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

/// <summary>
/// XTS API Client - Handles all HTTP communication
/// </summary>
public class XtsClient
{
    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromMinutes(5) }; // Increased for large data

    public string? Token { get; private set; }
    public string? UserId { get; private set; }
    public bool IsLoggedIn => !string.IsNullOrEmpty(Token);

    // Login and get token
    public async Task<bool> LoginAsync()
    {
        var payload = new
        {
            appKey = Config.ApiKey,
            secretKey = Config.SecretKey,
            source = Config.Source
        };

        var response = await PostAsync("/apimarketdata/auth/login", payload);
        Token = response?["result"]?["token"]?.ToString();
        UserId = response?["result"]?["userID"]?.ToString();

        return IsLoggedIn;
    }

    // Get master data for exchange
    public async Task<string> GetMasterAsync(string exchange)
    {
        var payload = new { exchangeSegmentList = new[] { exchange } };
        var response = await PostAsync("/apimarketdata/instruments/master", payload);
        return response?["result"]?.ToString() ?? "";
    }

    // Get OHLC data
    public async Task<string> GetOhlcAsync(string exchange, int instrumentId,
        DateTime start, DateTime end, int compression)
    {
        var query = $"exchangeSegment={exchange}&exchangeInstrumentID={instrumentId}" +
                    $"&startTime={Uri.EscapeDataString(start.ToString("MMM dd yyyy HHmmss"))}" +
                    $"&endTime={Uri.EscapeDataString(end.ToString("MMM dd yyyy HHmmss"))}" +
                    $"&compressionValue={compression}";

        var response = await GetAsync($"/apimarketdata/instruments/ohlc?{query}");
        return response?["result"]?["dataReponse"]?.ToString() ??
               response?["result"]?["dataResponse"]?.ToString() ?? "";
    }

    // Subscribe to instruments for streaming (1501=Touchline, 1502=MarketData, 1512=LTP)
    public async Task<JsonNode?> SubscribeAsync(string exchange, int[] instrumentIds, int xtsMessageCode = 1501)
    {
        var instruments = instrumentIds.Select(id => new
        {
            exchangeSegment = exchange == "NSECM" ? 1 : exchange == "NSEFO" ? 2 : 1,
            exchangeInstrumentID = id
        }).ToArray();

        var payload = new
        {
            instruments,
            xtsMessageCode
        };

        return await PostAsync("/apimarketdata/instruments/subscription", payload);
    }

    // Unsubscribe from instruments
    public async Task<JsonNode?> UnsubscribeAsync(string exchange, int[] instrumentIds, int xtsMessageCode = 1501)
    {
        var instruments = instrumentIds.Select(id => new
        {
            exchangeSegment = exchange == "NSECM" ? 1 : exchange == "NSEFO" ? 2 : 1,
            exchangeInstrumentID = id
        }).ToArray();

        var payload = new
        {
            instruments,
            xtsMessageCode
        };

        return await PutAsync("/apimarketdata/instruments/subscription", payload);
    }

    // HTTP POST
    private async Task<JsonNode?> PostAsync(string endpoint, object payload)
    {
        var url = Config.RootUrl.TrimEnd('/') + endpoint;
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        if (IsLoggedIn) request.Headers.Add("Authorization", Token);

        var response = await _http.SendAsync(request);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync());
    }

    // HTTP GET
    private async Task<JsonNode?> GetAsync(string endpoint)
    {
        var url = Config.RootUrl.TrimEnd('/') + endpoint;
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        if (IsLoggedIn) request.Headers.Add("Authorization", Token);

        var response = await _http.SendAsync(request);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync());
    }

    // HTTP PUT (for unsubscribe)
    private async Task<JsonNode?> PutAsync(string endpoint, object payload)
    {
        var url = Config.RootUrl.TrimEnd('/') + endpoint;
        var request = new HttpRequestMessage(HttpMethod.Put, url)
        {
            Content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json")
        };
        if (IsLoggedIn) request.Headers.Add("Authorization", Token);

        var response = await _http.SendAsync(request);
        return JsonNode.Parse(await response.Content.ReadAsStringAsync());
    }
}
