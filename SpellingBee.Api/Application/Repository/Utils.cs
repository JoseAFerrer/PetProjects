using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.Repository;

public static class Utils
{
    public static string GetLetterPathForToday()
    {
        var todayTicks = DateTimeOffset.UtcNow.UtcDateTime.Date.ToString(Constants.DateFormat) + ".txt";
        var path = Path.Combine(Constants.Paths.Letter, todayTicks);
        return path;
    } 
    
    public static string GetWordPathForToday()
    {
        var todayTicks = DateTimeOffset.UtcNow.UtcDateTime.Date.ToString(Constants.DateFormat) + ".json";
        var path = Path.Combine(Constants.Paths.Word, todayTicks);
        return path;
    } 
}