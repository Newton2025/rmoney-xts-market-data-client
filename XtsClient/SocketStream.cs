using SocketIOClient;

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

        // Build socket URL with auth
        var socketUrl = $"{Config.RootUrl}/?token={client.Token}&userID={client.UserId}" +
                        "&publishFormat=JSON&broadcastMode=Full";

        var socket = new SocketIOClient.SocketIO(socketUrl, new SocketIOOptions
        {
            Path = "/apimarketdata/socket.io",
            Transport = SocketIOClient.Transport.TransportProtocol.WebSocket
        });

        // Event handlers
        socket.OnConnected += (s, e) => Console.WriteLine("✅ Socket connected!");
        socket.OnDisconnected += (s, e) => Console.WriteLine("❌ Socket disconnected");

        // Listen for LTP updates (1512)
        socket.On("1512-json-full", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"📈 LTP: {data[..Math.Min(80, data.Length)]}...");
        });

        // Listen for Touchline (1501)
        socket.On("1501-json-full", response =>
        {
            var data = response.ToString();
            Console.WriteLine($"📊 Touchline: {data[..Math.Min(80, data.Length)]}...");
        });

        // Connect
        Console.WriteLine("🔌 Connecting...");
        await socket.ConnectAsync();

        Console.WriteLine("\n⏳ Listening for 10 seconds...\n");
        await Task.Delay(10000);

        await socket.DisconnectAsync();
        Console.WriteLine("🔌 Disconnected");
    }
}
