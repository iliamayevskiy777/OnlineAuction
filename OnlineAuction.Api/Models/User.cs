using MongoDB.Bson.Serialization.Attributes;

namespace OnlineAuction.Api.Models;

public class User : IEntity
{
    [BsonId]
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "User"; // "User" або "Admin"

    public string? RefreshToken { get; set; }

    public DateTime? RefreshTokenExpiryTime { get; set; }
}
