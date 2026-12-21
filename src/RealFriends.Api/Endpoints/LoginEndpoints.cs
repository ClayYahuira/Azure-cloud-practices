using Microsoft.EntityFrameworkCore;
using RealFriends.Api.Data;
using RealFriends.Api.Services;
using System.Text.Json;
using Azure.Storage.Queues;

namespace RealFriends.Api.Endpoints;

public record RequestCodeRequest(string Email);

public static class LoginEndpoints
{
    public static void MapLoginEndpoints(this WebApplication app)
    {
        app.MapPost("/login/request-code", RequestCode);
    }

    private static async Task<IResult> RequestCode(RequestCodeRequest request, AppDbContext db, QueueClient queueClient)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user is null)
        {
            user = new User { Email = email };
            db.Users.Add(user);
        }

        user.Code = LoginCode.Generate();
        await db.SaveChangesAsync();

        var message = new SendCodeMessage(user.Email, user.Code);
        await queueClient.SendMessageAsync(JsonSerializer.Serialize(message));
        return Results.Accepted();
    }
}
