using System.Security.Cryptography;

namespace RealFriends.Api.Services;

public static class LoginCode
{
    public static string Generate()
    {
        var number = RandomNumberGenerator.GetInt32(0, 1_000_000);
        return number.ToString("D6");
    }
}