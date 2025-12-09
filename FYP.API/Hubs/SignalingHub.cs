using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace FYP.API.Hubs
{
    public class SignalingHub : Hub
    {
        // 1. User joins the room
        public async Task JoinRoom(string roomId, string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
            await Clients.OthersInGroup(roomId).SendAsync("UserJoined", Context.ConnectionId, userId);
        }

        // 2. Exchange WebRTC Signals
        public async Task SendSignal(string targetConnectionId, string signalData)
        {
            await Clients.Client(targetConnectionId).SendAsync("ReceiveSignal", Context.ConnectionId, signalData);
        }

        // 3. End Meeting
        public async Task EndMeeting(string roomId)
        {
            await Clients.Group(roomId).SendAsync("MeetingEnded");
        }

        // --- Screen Share Permission Logic ---

        // A. Student asks Host for permission
        public async Task RequestScreenShare(string roomId, string studentName)
        {
            await Clients.Group(roomId).SendAsync("ScreenShareRequested", Context.ConnectionId, studentName);
        }

        // B. Host grants permission to specific Student
        public async Task AllowScreenShare(string studentConnectionId)
        {
            await Clients.Client(studentConnectionId).SendAsync("ScreenSharePermissionResult", true);
        }

        // C. Host denies permission
        public async Task DenyScreenShare(string studentConnectionId)
        {
            await Clients.Client(studentConnectionId).SendAsync("ScreenSharePermissionResult", false);
        }

        // D. NEW: Host allows/disallows EVERYONE
        public async Task ToggleScreenShareAccess(string roomId, bool isAllowed)
        {
            await Clients.Group(roomId).SendAsync("ScreenShareAccessUpdated", isAllowed);
        }

        // 4. Handle Disconnect
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await Clients.Others.SendAsync("UserLeft", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }
}