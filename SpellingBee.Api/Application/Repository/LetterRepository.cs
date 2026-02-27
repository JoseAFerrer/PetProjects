using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.Repository;

public interface ILetterRepository
{
    public Task SaveDayLetters(DayLetters dayLetters);
}

public class LetterRepository : ILetterRepository
{
    public async Task SaveDayLetters(DayLetters dayLetters)
    {
        await File.AppendAllLinesAsync(Constants.LetterPath, [dayLetters.ToString()]);
    }
}