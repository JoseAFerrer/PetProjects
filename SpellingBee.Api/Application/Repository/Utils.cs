using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.Repository;

public static class Utils
{
    public static string GetTodayPath()
    {
        var todayTicks = DateTimeOffset.UtcNow.UtcDateTime.Date.Ticks + ".txt";
        var path = Path.Combine(Constants.LetterPath, todayTicks);
        return path;
    } 
}