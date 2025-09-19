using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Price_Prediction.Server.Hubs
{
    public class PriceHub : Hub
    {
        public async Task SendPriceUpdate(string symbol, string price)
        {
            await Clients.All.SendAsync("ReceivePrice", symbol, price);
        }
    }
}
