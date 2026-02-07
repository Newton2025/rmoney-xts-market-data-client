using SocketIOClient;
using SocketIOClient.Transport;

/// <summary>
/// Demo 4: Stream Real-time Data Using Socket
/// </summary>
public static class SocketStream
{
    public static async Task Run(XtsClient client)
    {
        Console.WriteLine("\n═══ DEMO 4: SOCKET STREAMING ═══\n");

        // Ensure logged in
        if (!client.IsLoggedIn) await client.LoginAsync();

        // Pass auth params via Query (not baked into the URL)
        var socket = new SocketIOClient.SocketIO(Config.RootUrl, new SocketIOOptions
        {
            Path = "/apimarketdata/socket.io",
            Transport = TransportProtocol.WebSocket,
            Reconnection = true,
            ReconnectionAttempts = 5,
            ReconnectionDelay = 1000,
            ReconnectionDelayMax = 50000,
            EIO = SocketIO.Core.EngineIO.V3,
            Query = new Dictionary<string, string>
            {
                ["token"] = client.Token!,
                ["userID"] = client.UserId!,
                ["publishFormat"] = "JSON",
                ["broadcastMode"] = "Full"
            }
        });

        // Connection events
        socket.OnConnected += (s, e) =>
            Console.WriteLine("✅ Socket connected!");

        socket.OnDisconnected += (s, e) =>
            Console.WriteLine($"❌ Socket disconnected: {e}");

        socket.OnError += (s, e) =>
            Console.WriteLine($"⚠️  Socket error: {e}");

        socket.OnReconnectAttempt += (s, attempt) =>
            Console.WriteLine($"🔄 Reconnection attempt #{attempt}...");

        socket.OnReconnectFailed += (s, e) =>
            Console.WriteLine("❌ Reconnection failed");

        // General message
        socket.On("message", response =>
        {
            Console.WriteLine($"💬 Message: {response}");
        });

        // Touchline (1501)
        socket.On("1501-json-full", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"📊 Touchline Full: {Truncate(data)}");
        });

        socket.On("1501-json-partial", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"📊 Touchline Partial: {Truncate(data)}");
        });

        // Market Data (1502)
        socket.On("1502-json-full", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"📈 Market Data Full: {Truncate(data)}");
        });

        socket.On("1502-json-partial", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"📈 Market Data Partial: {Truncate(data)}");
        });

        // Candle Data (1505)
        socket.On("1505-json-full", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"🕯️ Candle Full: {Truncate(data)}");
        });

        socket.On("1505-json-partial", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"🕯️ Candle Partial: {Truncate(data)}");
        });

        // Market Status (1507)
        socket.On("1507-json-full", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"🏦 Market Status: {Truncate(data)}");
        });

        // Open Interest (1510)
        socket.On("1510-json-full", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"📉 OI Full: {Truncate(data)}");
        });

        socket.On("1510-json-partial", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"📉 OI Partial: {Truncate(data)}");
        });

        // Last Traded Price (1512)
        socket.On("1512-json-full", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"💰 LTP Full: {Truncate(data)}");
        });

        socket.On("1512-json-partial", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"💰 LTP Partial: {Truncate(data)}");
        });

        // Instrument Change (1105)
        socket.On("1105-json-full", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"🔔 Instrument Change Full: {Truncate(data)}");
        });

        socket.On("1105-json-partial", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"🔔 Instrument Change Partial: {Truncate(data)}");
        });

        // Connect
        try
        {
            Console.WriteLine("🔌 Connecting to socket...");
            await socket.ConnectAsync();

            // Subscribe to some sample instruments (Top 5 Nifty 50)
            // You need to subscribe via HTTP API for the socket to start streaming
            Console.WriteLine("\n📋 Subscribing to instruments...");
            var sampleInstruments = new[] { 2885, 11536, 1333, 1594, 4963 }; // RELIANCE, TCS, HDFCBANK, INFY, ICICIBANK

            // Subscribe for Touchline (1501)
            var subResult = await client.SubscribeAsync("NSECM", sampleInstruments, 1501);
            Console.WriteLine($"   Touchline (1501): {subResult?["description"]}");

            // Subscribe for LTP (1512)
            subResult = await client.SubscribeAsync("NSECM", sampleInstruments, 1512);
            Console.WriteLine($"   LTP (1512): {subResult?["description"]}");

            Console.WriteLine("\n⏳ Listening for 30 seconds...\n");
            await Task.Delay(30000);

            await socket.DisconnectAsync();
            Console.WriteLine("🔌 Disconnected");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Socket connection failed: {ex.Message}");
        }
    }

    private static string Truncate(string data, int maxLen = 120)
        => data.Length > maxLen ? data[..maxLen] + "..." : data;
}
