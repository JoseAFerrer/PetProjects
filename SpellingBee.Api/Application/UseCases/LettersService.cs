using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.UseCases;

public interface ILetterService
{
    public DayLetters GetLetters();
}

public class LetterService : ILetterService
    {
    private static readonly char[] Consonants = ['b', 'c', 'd', 'f', 'g', 'h', 'j', 'k', 'l', 'm','n', 'ñ', 'p','q','r','s','t','v','w','x','y','z'];
    private static readonly char[] Vowels = ['a', 'e', 'i', 'o', 'u'];
    private const int MaxSize = 7;
    public DayLetters GetLetters()
    {
        var numberOfVowels = Random.Shared.Next(2, Vowels.Length);
        var numberOfConsonants = MaxSize - numberOfVowels;

        var letters = new DayLetters();

        for (var i = 0; i < numberOfVowels; i++)
        {
            letters.Add(GetVowel());
        }

        for (var i = 0; i < numberOfConsonants; i++)
        {
            letters.Add(GetConsonant());
        }
        return letters;
    }

    private static char GetVowel()
    {
        return Vowels[Random.Shared.Next(Vowels.Length)];
    }
    
    private static char GetConsonant()
    {
        return Consonants[Random.Shared.Next(Consonants.Length)];
    }
}