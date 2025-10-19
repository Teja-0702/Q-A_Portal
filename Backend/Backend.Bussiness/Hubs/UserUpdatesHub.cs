namespace Backend.Bussiness;

using System.Security.Claims;
using Microsoft.AspNetCore.SignalR;
using shared;

public class UserUpdatesHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var nameIdentifier = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var subject = Context.User?.FindFirst("sub")?.Value;
        Console.WriteLine($"NameIdentifier: {nameIdentifier}, Sub: {subject}, UserIdentifier: {Context.UserIdentifier}");
        await base.OnConnectedAsync();
    }
    // public async Task sendNewUserDetails(int userId,AuthDto data)
    // {
    //     await Clients.User(userId.ToString()).SendAsync("ReceiveUserUpdate", data);
    // }
}