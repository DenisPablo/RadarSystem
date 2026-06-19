using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace RadarSystem.WebApi.Hubs;

public class RadarHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        System.Console.WriteLine($"Cliente conectado: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        System.Console.WriteLine($"Cliente desconectado: {Context.ConnectionId}");
        await base.OnDisconnectedAsync(exception);
    }
}