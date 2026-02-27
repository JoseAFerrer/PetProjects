using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.UseCases;

public interface IWordService
{
    public string[] GetWordsWithLetters(DayLetters dayLetters);

}

public class WordService : IWordService
{
    public string[] GetWordsWithLetters(DayLetters dayLetters)
    {
        return [];
        throw new NotImplementedException();
    }
}