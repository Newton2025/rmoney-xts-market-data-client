/// <summary>
/// Task 3: Download F&O 1-min Data for HDFCBANK, NIFTY - Saves to CSV
/// </summary>
public static class FoData
{
    private static readonly string[] Underlyings = { "HDFCBANK", "NIFTY" };
    private static readonly string CsvFolder = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "csv");

    public static async Task Run(XtsClient client)
    {
        Console.WriteLine("\n═══ TASK 3: F&O 1-MIN DATA (HDFCBANK, NIFTY) ═══\n");

        if (!client.IsLoggedIn) await client.LoginAsync();

        Directory.CreateDirectory(CsvFolder);

        Console.WriteLine("📥 Fetching NSEFO master data...");
        var master = await client.GetMasterAsync("NSEFO");
        var lines = master.Split('\n');

        foreach (var underlying in Underlyings)
        {
            var future = lines.FirstOrDefault(l => 
                l.Contains(underlying) && l.Split('|').Length == 21);
            
            if (future == null) continue;

            var parts = future.Split('|');
            var instrumentId = int.Parse(parts[1]);
            var contractName = parts[6];

            Console.WriteLine($"\n📊 {contractName} (ID: {instrumentId})");

            var ohlc = await client.GetOhlcAsync("NSEFO", instrumentId,
                DateTime.Now.AddDays(-1), DateTime.Now, 60);

            var records = ohlc.Split(',', StringSplitOptions.RemoveEmptyEntries);
            
            // Save to CSV with proper tabular format
            var csvPath = Path.Combine(CsvFolder, $"{underlying}_FO_1min.csv");
            await SaveToCsv(csvPath, records, underlying, contractName);
            
            Console.WriteLine($"   ✅ Saved {records.Length} records to: csv/{underlying}_FO_1min.csv");

            await Task.Delay(300);
        }

        Console.WriteLine($"\n📁 All CSV files saved in: {Path.GetFullPath(CsvFolder)}");
    }

    private static async Task SaveToCsv(string path, string[] records, string underlying, string contract)
    {
        var sb = new System.Text.StringBuilder();
        
        // Header with proper columns
        sb.AppendLine("Underlying,Contract,Date,Time,Open,High,Low,Close,Volume,OpenInterest");

        foreach (var record in records)
        {
            var p = record.Split('|');
            if (p.Length >= 7)
            {
                var dt = DateTimeOffset.FromUnixTimeSeconds(long.Parse(p[0])).DateTime;
                sb.AppendLine($"{underlying},{contract},{dt:yyyy-MM-dd},{dt:HH:mm:ss},{p[1]},{p[2]},{p[3]},{p[4]},{p[5]},{p[6]}");
            }
        }

        await File.WriteAllTextAsync(path, sb.ToString());
    }
}
