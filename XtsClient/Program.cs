using System.Text;
using System.Text.Json.Nodes;

Console.OutputEncoding = Encoding.UTF8;

// Load credentials from .env file
Config.Load();

Console.WriteLine();
Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
Console.WriteLine("║        XTS API CLIENT - C# IMPLEMENTATION                ║");
Console.WriteLine("╠══════════════════════════════════════════════════════════╣");
Console.WriteLine("║  1. Market Data Login                                    ║");
Console.WriteLine("║  2. Download OHLC for Equity (Top 5 Nifty 50)           ║");
Console.WriteLine("║  3. Download F&O 1-min Data (HDFCBANK, NIFTY)           ║");
Console.WriteLine("║  4. Stream Data Using Socket                            ║");
Console.WriteLine("║  0. Exit                                                 ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════╝");

// Create shared client
var client = new XtsClient();

while (true)
{
    Console.Write("\nEnter choice (0-4): ");
    var input = Console.ReadLine();

    switch (input)
    {
        case "1": await MarketDataLogin.Run(client); break;
        case "2": await EquityOhlc.Run(client); break;
        case "3": await FoData.Run(client); break;
        case "4": await SocketStream.Run(client); break;
        case "0": Console.WriteLine("\n👋 Goodbye!\n"); return;
        default: Console.WriteLine("❌ Invalid choice"); break;
    }
}
