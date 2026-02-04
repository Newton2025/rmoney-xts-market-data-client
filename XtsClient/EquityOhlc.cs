/// <summary>
/// Task 2: Download OHLC for Top 5 Nifty 50 Stocks - Saves to CSV
/// </summary>
public static class EquityOhlc
{
    private static readonly string[] Stocks = { "RELIANCE", "TCS", "HDFCBANK", "INFY", "ICICIBANK" };
    private static readonly string CsvFolder = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "csv");

    public static async Task Run(XtsClient client)
    {
        Console.WriteLine("\n═══ TASK 2: EQUITY OHLC (Top 5 Nifty 50) ═══\n");

        if (!client.IsLoggedIn) await client.LoginAsync();

        Directory.CreateDirectory(CsvFolder);

        Console.WriteLine("📥 Fetching NSECM master data...");
        var master = await client.GetMasterAsync("NSECM");
        var lines = master.Split('\n');

        foreach (var stock in Stocks)
        {
            var found = lines.FirstOrDefault(l => l.Contains($"|{stock}|") && l.Contains("|EQ|"));
            if (found == null) continue;

            var instrumentId = int.Parse(found.Split('|')[1]);
            Console.WriteLine($"\n📊 {stock} (ID: {instrumentId})");

            var ohlc = await client.GetOhlcAsync("NSECM", instrumentId,
                DateTime.Now.AddDays(-7), DateTime.Now, 86400);

            var records = ohlc.Split(',', StringSplitOptions.RemoveEmptyEntries);

            // Save to CSV with proper tabular format
            var csvPath = Path.Combine(CsvFolder, $"{stock}_OHLC.csv");
            await SaveToCsv(csvPath, records, stock);

            Console.WriteLine($"   ✅ Saved {records.Length} records to: csv/{stock}_OHLC.csv");

            await Task.Delay(300);
        }

        Console.WriteLine($"\n📁 All CSV files saved in: {Path.GetFullPath(CsvFolder)}");
    }

    private static async Task SaveToCsv(string path, string[] records, string symbol)
    {
        var sb = new System.Text.StringBuilder();

        // Header with proper columns
        sb.AppendLine("Symbol,Date,Time,Open,High,Low,Close,Volume,OpenInterest");

        foreach (var record in records)
        {
            var p = record.Split('|');
            if (p.Length >= 7)
            {
                var dt = DateTimeOffset.FromUnixTimeSeconds(long.Parse(p[0])).DateTime;
                sb.AppendLine($"{symbol},{dt:yyyy-MM-dd},{dt:HH:mm:ss},{p[1]},{p[2]},{p[3]},{p[4]},{p[5]},{p[6]}");
            }
        }

        await File.WriteAllTextAsync(path, sb.ToString());
    }
}
