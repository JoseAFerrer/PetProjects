using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Domain;
using SpellingBee.Api.Presentation;

namespace SpellingBee.Api.Application.UseCases;

public interface IWordService
{
    public Task<ValidateWordResult> ValidateSpelling(string word);
    public string[] GetWordsWithLetters(DayLetters dayLetters);

}

public class WordService(ILetterRepository letterRepository) : IWordService
{
    // TODO: implement fancy way of applying all rules, define rules somewhere else and invoke them by interface...
    public async Task<ValidateWordResult> ValidateSpelling(string word)
    {
        var todayLetters = await letterRepository.GetTodayLetters();

        var error = WordError.NoError;
        if (!word.RightLength()) error = WordError.TooShort;
        if (!word.AllLettersAreValid(todayLetters)) error = WordError.HasWrongLetters;
        if (!word.ContainsMainLetter(todayLetters)) error = WordError.DoesNotContainCentralLetter;
        
        return error != WordError.NoError
            ? new ValidateWordResult(false, error)
            : new ValidateWordResult(true, error);
    }


    public string[] GetWordsWithLetters(DayLetters dayLetters)
    {
        return [];
        throw new NotImplementedException();
    }
}

public record ValidateWordResult(bool Valid, WordError WordError);