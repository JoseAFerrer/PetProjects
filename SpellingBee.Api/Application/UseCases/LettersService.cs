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
    private static readonly char[] AccentedVowels = ['á', 'é', 'í', 'ó', 'ú'];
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
        var oppositeVowels = Vowels.Except(letters).ToList();
        var basicOpposites = Consonants.Except(letters).Concat(oppositeVowels);
        var accentedOppositeVowels = GetAccentedVowels(oppositeVowels); 
        return basicOpposites.Concat(accentedOppositeVowels).ToList();
    }

    public static List<char> GetAccentedVowels(List<char> requestedVowels)
    {
        var accentedVowels = new List<char>();
        foreach (var vowel in requestedVowels)
        {
            if (vowel == Vowels[0]) accentedVowels.Add(AccentedVowels[0]);
            if (vowel == Vowels[1]) accentedVowels.Add(AccentedVowels[1]);
            if (vowel == Vowels[2]) accentedVowels.Add(AccentedVowels[2]);
            if (vowel == Vowels[3]) accentedVowels.Add(AccentedVowels[3]);
            if (vowel == Vowels[4]) accentedVowels.Add(AccentedVowels[4]);
        }
        
        return accentedVowels;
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