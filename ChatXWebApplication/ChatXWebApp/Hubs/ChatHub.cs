using Application_Layer.DTO_s.Response;
using Microsoft.AspNetCore.SignalR;

namespace ChatXWebApp.Hubs
{
    public class ChatHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            Console.WriteLine("🔥 CLIENT CONNECTED TO CHAT HUB!");

            Console.WriteLine($"Connection ID: {Context.ConnectionId}");

            await base.OnConnectedAsync();
        }

        public async Task SendToUser(string targetUserId, MessagesResponse msgRes)
        {
            await Clients.User(targetUserId).SendAsync("ReceiveMessage", msgRes);

            await Clients.Caller
               .SendAsync("ReceiveMessage", msgRes);
        }
        public async Task JoinConversation(Guid conversationId)
        {
            // Validate authenticated user is a conversation member here.
            await Groups.AddToGroupAsync(Context.ConnectionId, conversationId.ToString());
        }

        public async Task LeaveConversation(Guid conversationId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, conversationId.ToString());
        }

        public async Task UserTyping(Guid conversationId)
        {
            await Clients.OthersInGroup(conversationId.ToString())
                .SendAsync("UserTyping");
        }

        public async Task UserStoppedTyping(Guid conversationId)
        {
            await Clients.OthersInGroup(conversationId.ToString())
                .SendAsync("UserStoppedTyping");
        }
    }
}