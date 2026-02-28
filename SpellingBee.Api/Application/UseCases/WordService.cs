using System.Buffers;
using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Domain;
using SpellingBee.Api.Infrastructure;
using SpellingBee.Api.Presentation;
using SpellingBee.Api.Presentation.Dtos;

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

        var error = WordResult.Success;
        if (!word.RightLength()) error = WordResult.TooShort;
        if (!word.AllLettersAreValid(todayLetters)) error = WordResult.HasWrongLetters;
        if (!word.ContainsMainLetter(todayLetters)) error = WordResult.DoesNotContainCentralLetter;
        
        return error != WordResult.Success
            ? new ValidateWordResult(false, error, [])
            : new ValidateWordResult(true, error, []);
    }
    
    public async Task<ValidateWordResult> CheckValidWord(string word, DailyWords foundWords, DailyWords dailyWords)
    {
        if (foundWords.WordsAndScores.ContainsKey(word) || foundWords.WordsAndScores.Any(x => x.Value.Unaccented == word))
        {
            return new ValidateWordResult(false, WordResult.AlreadyInList, []);
        }

        var matchingWords = dailyWords.WordsAndScores
            .Where(x => x.Value.Unaccented == word)
            .Select(x => x.Value)
            .ToArray();

        if (matchingWords.Length < 1)
        {
            return new ValidateWordResult(false, WordResult.DoesNotExist, [], 0);
        }
        
        return new ValidateWordResult(
            true,
            WordResult.Success,
            matchingWords,
            matchingWords.Sum(x => x.Score));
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

public record ValidateWordResult(bool Valid, WordResult WordResult, DailyWord[] ValidWords, int? Score = null);