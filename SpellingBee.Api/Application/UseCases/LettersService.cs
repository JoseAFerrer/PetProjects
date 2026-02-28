using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Application.UseCases;

public interface ILetterService
{
    public DayLetters GetSevenLetters();
    public List<char> GetOppositeLetters(DayLetters letters);
}

public class LetterService : ILetterService
    {
    private static readonly char[] Consonants = ['b', 'c', 'd', 'f', 'g', 'h', 'j', 'k', 'l', 'm','n', 'ñ', 'p','q','r','s','t','v','w','x','y','z'];
    private static readonly char[] Vowels = ['a', 'e', 'i', 'o', 'u'];
    private const int MaxSize = 7;
    private const int MaxIterationsWhenGenerating = 1000;
    public DayLetters GetSevenLetters()
    {
        var numberOfVowels = Random.Shared.Next(2, 4);
        var letters = new DayLetters();

        AddLetters(letters, numberOfVowels, GetVowel);
        AddLetters(letters, MaxSize, GetConsonant);
        var randomizedLetters = letters.OrderBy(_ => Random.Shared.Next()).ToList();
        return DayLetters.FromChars(randomizedLetters);
    }

    public List<char> GetOppositeLetters(DayLetters letters)
    {
        return Consonants.Except(letters).Concat(Vowels.Except(letters)).ToList();
    }
    
    private static void AddLetters(DayLetters letters, int maxLetters, Func<char> getLetter)
    {
        var iterator = 0;
        while (letters.Count < maxLetters && iterator < MaxIterationsWhenGenerating)
        {
            var newLetter = getLetter();
            if (!letters.Contains(newLetter))
            {
                letters.Add(newLetter);
            }
            iterator++;
        }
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