using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.Repository;

public static class Utils
{
    public static string GetLetterPathForToday()
    {
        var todayTicks = DateTimeOffset.UtcNow.UtcDateTime.Date.Ticks + ".txt";
        var path = Path.Combine(Constants.LetterPath, todayTicks);
        return path;
    } 
    
    public static string GetWordPathForToday()
    {
        var todayTicks = DateTimeOffset.UtcNow.UtcDateTime.Date.Ticks + ".json";
        var path = Path.Combine(Constants.WordPath, todayTicks);
        return path;
    } 
}