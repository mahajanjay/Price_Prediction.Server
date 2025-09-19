using Microsoft.AspNetCore.SignalR;
using Price_Prediction.Server.Hubs;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace Price_Prediction.Server.Services
{
    public class BinanceWebSocketService : BackgroundService
    {
        private readonly IHubContext<PriceHub> _hubContext;
        private readonly Uri _binanceUri;
        private ClientWebSocket _webSocket;

        public BinanceWebSocketService(IHubContext<PriceHub> hubContext)
        {
            _hubContext = hubContext;
            _binanceUri = new Uri("wss://stream.binance.com:9443/ws/btcusdt@ticker");
            _webSocket = new ClientWebSocket();
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await ConnectToBinance(stoppingToken);
        }

        private async Task ConnectToBinance(CancellationToken cancellationToken)
        {
            await _webSocket.ConnectAsync(_binanceUri, cancellationToken);

            var buffer = new byte[4096];

            while (!cancellationToken.IsCancellationRequested)
            {
                var result = await _webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    await _webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed by server", cancellationToken);
                    break;
                }

                var json = Encoding.UTF8.GetString(buffer, 0, result.Count);

                try
                {
                    using var doc = JsonDocument.Parse(json);
                    var price = doc.RootElement.GetProperty("c").GetString(); // "c" = current price
                    await _hubContext.Clients.All.SendAsync("ReceivePrice", "BTCUSDT", price);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error parsing message: {ex.Message}");
                }
            }
        }
    }
}
