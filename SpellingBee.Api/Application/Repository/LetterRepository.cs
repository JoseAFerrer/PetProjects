using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.Repository;

public interface ILetterRepository
{
    public Task SaveDayLetters(DayLetters dayLetters);
    public Task<DayLetters> GetTodayLetters();

}

public class LetterRepository : ILetterRepository
{
    public async Task SaveDayLetters(DayLetters dayLetters)
    {
        var path = GetTodayPath();
        await File.AppendAllLinesAsync(path, [dayLetters.ToString()]);
    }

    public async Task<DayLetters> GetTodayLetters()
    {
        var lines = await File.ReadAllLinesAsync(GetTodayPath());
        return DayLetters.FromString(lines.First());
    }

    private static string GetTodayPath()
    {
        var todayTicks = DateTimeOffset.UtcNow.UtcDateTime.Date.Ticks + ".txt";
        var path = Path.Combine(Constants.LetterPath, todayTicks);
        return path;
    }
}