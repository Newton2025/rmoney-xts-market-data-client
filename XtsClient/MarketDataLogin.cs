/// <summary>
/// Demo 1: Market Data Login
/// </summary>
public static class MarketDataLogin
{
    public static async Task Run(XtsClient client)
    {
        Console.WriteLine("\n═══ DEMO 1: MARKET DATA LOGIN ═══\n");

        try
        {
            var success = await client.LoginAsync();
            
            if (success)
            {
                Console.WriteLine("✅ Login successful!");
                Console.WriteLine($"   Token: {client.Token?[..30]}...");
                Console.WriteLine($"   UserID: {client.UserId}");
            }
            else
            {
                Console.WriteLine("❌ Login failed");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error: {ex.Message}");
        }
    }
}
