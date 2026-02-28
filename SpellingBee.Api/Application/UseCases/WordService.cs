using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.UseCases;

public interface IWordService
{
    public Task<bool> ValidateWord(string word);
    public string[] GetWordsWithLetters(DayLetters dayLetters);

}

public class WordService(ILetterRepository letterRepository) : IWordService
{
    // TODO: implement fancy way of applying all rules, define rules somewhere else and invoke them by interface...
    public async Task<bool> ValidateWord(string word)
    {
        var validWord = true;
        var todayLetters = await letterRepository.GetTodayLetters();

        if (!word.RightLength()) return false;
        if (!word.AllLettersAreValid(todayLetters)) return false;
        if (!word.ContainsMainLetter(todayLetters)) return false;
        
        return validWord;
    }


    public string[] GetWordsWithLetters(DayLetters dayLetters)
    {
        return [];
        throw new NotImplementedException();
    }
}