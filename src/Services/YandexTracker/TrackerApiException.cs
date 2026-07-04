namespace Pomidor.Services.YandexTracker;

public class TrackerApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
