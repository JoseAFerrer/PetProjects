using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.Repository;

public static class Utils
{
    public static string GetLetterPathForToday()
    {
        var letterFileName =  GetTodayTicks + ".txt"; 
        return Path.Combine(Constants.Paths.Letter, letterFileName);
    } 
    
    public static string GetWordPathForToday()
    {
        var wordFileName = GetTodayTicks + ".json"; 
        return Path.Combine(Constants.Paths.Word, wordFileName);
    } 
    
    public static string GetUserPathForToday()
    {
        var userFileName = GetTodayTicks + ".json";
        return Path.Combine(Constants.Paths.User, userFileName);
    }

    private static string GetTodayTicks => DateTimeOffset.UtcNow.UtcDateTime.Date.ToString(Constants.DateFormat);
}