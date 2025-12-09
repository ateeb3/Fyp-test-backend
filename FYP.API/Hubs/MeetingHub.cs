using Microsoft.AspNetCore.SignalR;

namespace FYP.API.Hubs
{
    public class MeetingHub : Hub
    {
        // Called when a user joins a meeting
        public async Task JoinMeeting(string meetingLink, string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, meetingLink);
            await Clients.Group(meetingLink).SendAsync("UserJoined", userId);
        }

        // Signaling: send offer/answer/ICE candidate
        public async Task SendSignal(string meetingLink, string receiverConnectionId, object signal)
        {
            await Clients.Client(receiverConnectionId).SendAsync("ReceiveSignal", Context.ConnectionId, signal);
        }

        // Called when a user leaves
        public async Task LeaveMeeting(string meetingLink, string userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, meetingLink);
            await Clients.Group(meetingLink).SendAsync("UserLeft", userId);
        }
    }
}
