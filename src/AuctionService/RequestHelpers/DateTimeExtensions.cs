namespace AuctionService;

public static class DateTimeExtensions
{
    // A client time with an offset is converted to UTC. A time with no zone is read as UTC,
    // never as the server's local time.
    public static DateTime AsUtc(this DateTime value) =>
        value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();
}
