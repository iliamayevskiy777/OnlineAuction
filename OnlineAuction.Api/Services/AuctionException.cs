namespace OnlineAuction.Api.Services;

public class AuctionException : Exception
{
    public int StatusCode { get; }

    public AuctionException(string message, int statusCode = 400) : base(message) => StatusCode = statusCode;

    public static AuctionException NotFound(string entity, int id) =>
        new($"{entity} з Id={id} не знайдено.", 404);

    public static AuctionException Conflict(string message) => new(message, 409);
}
