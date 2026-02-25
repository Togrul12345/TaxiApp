using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiApp.Persistence.SignalR
{
    public class ChatHub : Hub
    {
        // Hərkəsə mesaj göndərmək
        public async Task SendMessageToAll(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        // Müəyyən istifadəçiyə mesaj göndərmək
        public async Task SendMessageToUser(string receiverConnectionId, string user, string message)
        {
            await Clients.Client(receiverConnectionId).SendAsync("ReceiveMessage", user, message);
        }

        // Qrup (group) ilə mesajlaşma
        public async Task SendMessageToGroup(string groupName, string user, string message)
        {
            await Clients.Group(groupName).SendAsync("ReceiveMessage", user, message);
        }

        public async Task SendOffer(string callId, object offer)
        {
            await Clients.Group(callId).SendAsync("ReceiveOffer", offer);
        }

        public async Task SendAnswer(string callId, object answer)
        {
            await Clients.Group(callId).SendAsync("ReceiveAnswer", answer);
        }
    }
}
