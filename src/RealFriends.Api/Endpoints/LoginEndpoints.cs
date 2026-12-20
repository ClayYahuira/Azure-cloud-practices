using Microsoft.EntityFrameworkCore;
using RealFriends.Api.Data;
using RealFriends.Api.Services;

namespace RealFriends.Api.Endpoints;

public record RequestCodeRequest(string Email);

public static class LoginEndpoints
{
    public static void MapLoginEndpoints(this WebApplication app)
    {
        app.MapPost("/login/request-code", RequestCode);
    }

    private static async Task<IResult> RequestCode(RequestCodeRequest request, AppDbContext db)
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

        return Results.Accepted();
    }
}
