namespace RealFriends.Api.Data;

public class User
{
    public int Id { get; set; }
    public required string Email { get; set; }
    public string? Code { get; set; }
}