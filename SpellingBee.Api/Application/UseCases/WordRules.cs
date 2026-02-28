using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.UseCases;

public static class WordRules
{
    public static bool RightLength(this string word) => word.Length >= 4;
    
    public static bool AllLettersAreValid(this string word, DayLetters todayLetters)
    {
        var validLetters = todayLetters.Concat(LetterService.GetAccentedVowels(todayLetters));
        return word.All(validLetters.Contains);
    }
    
    public static bool ContainsMainLetter(this string word, DayLetters todayLetters)
    {
        return word.Contains(todayLetters.GetCentralLetter());
    }
}