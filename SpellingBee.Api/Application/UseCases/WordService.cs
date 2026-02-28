using System.Buffers;
using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Domain;
using SpellingBee.Api.Presentation;

namespace SpellingBee.Api.Application.UseCases;

public interface IWordService
{
    public Task<ValidateWordResult> CheckSpelling(string word);
    public Task<ValidateWordResult> CheckValidWord(string word, DailyWords foundWords, DailyWords dailyWords);
    public Task<DailyWords> GetWordsForLetters(DayLetters dayLetters);

}

public class WordService(ILetterService letterService, ILetterRepository letterRepository, IWordRepository wordRepository) : IWordService
{
    // TODO: implement fancy way of applying all rules, define rules somewhere else and invoke them by interface...
    public async Task<ValidateWordResult> CheckSpelling(string word)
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
    
    public async Task<ValidateWordResult> CheckValidWord(string word, DailyWords foundWords, DailyWords dailyWords)
    {
        if (foundWords.WordsAndScores.ContainsKey(word))
        {
            return new ValidateWordResult(false, WordError.AlreadyInList);
        }

        var wordExists = dailyWords.WordsAndScores.TryGetValue(word, out var wordScore);
        return wordExists
            ? new ValidateWordResult(true, WordError.NoError, wordScore)
            : new ValidateWordResult(false, WordError.DoesNotExist, wordScore);
    }


    public async Task<DailyWords> GetWordsForLetters(DayLetters dayLetters)
    {
        var fullDictionary = await wordRepository.GetFullDictionary();

        var oppositeLetters = letterService.GetOppositeLetters(dayLetters).ToArray();

        var reducedDictionary = fullDictionary
            .Where(x => 
                x.Length >= Constants.MinWordLength &&
                x.ContainsMainLetter(dayLetters) &&
                x.ToLower().IndexOfAny(oppositeLetters) < 0
            ).ToList();
        
        return new DailyWords(reducedDictionary, dayLetters);
    }
}

public record ValidateWordResult(bool Valid, WordError WordError, int? Score = null);