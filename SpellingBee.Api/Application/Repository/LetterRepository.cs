using SpellingBee.Api.Domain;
using SpellingBee.Api.Infrastructure;

namespace SpellingBee.Api.Application.Repository;

public interface ILetterRepository
{
    public Task SaveDayLetters(DayLetters dayLetters);
    public Task<DayLetters> GetTodayLetters();
    public bool DoesLetterFileForTodayExist();

}

public class LetterRepository : ILetterRepository
{
    public async Task SaveDayLetters(DayLetters dayLetters)
    {
        var path = Utils.GetLetterPathForToday();
        await File.AppendAllLinesAsync(path, [dayLetters.ToString()]);
    }

    public async Task<DayLetters> GetTodayLetters()
    {
        var lines = await File.ReadAllLinesAsync(Utils.GetLetterPathForToday());
        var firstLine = lines.FirstOrDefault();
        return firstLine is null ? [] : DayLetters.FromString(firstLine);
    }
    
    public bool DoesLetterFileForTodayExist()
    {
        return File.Exists(Utils.GetLetterPathForToday());
    }
}