/// <summary>
/// Loads credentials from .env file
/// </summary>
public static class Config
{
    public static string ApiKey { get; private set; } = "";
    public static string SecretKey { get; private set; } = "";
    public static string RootUrl { get; private set; } = "";
    public static string Source { get; private set; } = "WEBAPI";

    public static void Load()
    {
        var envPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".env");
        if (!File.Exists(envPath)) envPath = ".env";

        if (File.Exists(envPath))
        {
            foreach (var line in File.ReadAllLines(envPath))
            {
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('#')) continue;

                var parts = line.Split('=', 2);
                if (parts.Length != 2) continue;

                var key = parts[0].Trim();
                var value = parts[1].Trim().Trim('"').Trim('\''); // Remove quotes

                switch (key)
                {
                    case "XTS_API_KEY": ApiKey = value; break;
                    case "XTS_SECRET_KEY": SecretKey = value; break;
                    case "XTS_ROOT_URL": RootUrl = value; break;
                    case "XTS_SOURCE": Source = value; break;
                }
            }
            Console.WriteLine("✅ Credentials loaded from .env");
        }
        else
        {
            Console.WriteLine("⚠️  .env file not found. Create .env with credentials.");
        }
    }
}
