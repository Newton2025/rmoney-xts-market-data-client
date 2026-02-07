# XTS Market Data Client

Job assignment for RMoney India. Built a console app in C# that connects to XTS Market Data API.

**What it does:**
- Logs in and gets auth token
- Downloads historical OHLC for top Nifty 50 stocks
- Fetches F&O option chain data  
- Streams live market data via WebSocket

## Setup

1. Clone this repo
2. Create `.env` file in XtsClient folder:
   ```
   XTS_API_KEY=your_key
   XTS_SECRET_KEY=your_secret
   XTS_ROOT_URL=https://xts.rmoneyindia.co.in:3000
   XTS_SOURCE=WEBAPI
   ```
3. Run it:
   ```
   dotnet run --project XtsClient
   ```

## Project Structure

```
XtsClient/
  Program.cs        - Main menu
  Config.cs         - Loads .env file
  XtsClient.cs      - API calls (login, master, ohlc)
  EquityOhlc.cs     - Downloads OHLC to CSV
  FoData.cs         - Option chain stuff
  SocketStream.cs   - WebSocket connection
  csv/              - Output files go here
```

## Tech

- C# / .NET 10
- HttpClient for REST calls
- System.Text.Json for parsing
- SocketIOClient for WebSocket

## Notes

- OHLC data gets saved as CSV in the csv folder
- WebSocket needs the market to be open to see live data
- Token expires after some time, just re-run login

## Author

Ravish Kumar Tiwari  
Final Year B.Tech Student, Supreme Knowledge Foundation Group of Institutions

- Phone: 9616812604
- Email: Ravish.tiwari2024@gmail.com
- Portfolio: https://rtiwari.netlify.app/
- LinkedIn: https://www.linkedin.com/in/ravish-kumar-tiwari/
