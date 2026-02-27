namespace SpellingBee.Application.UseCases;

public interface ILetterService
{
    public char[] GetTodayLetters();
}

public class LetterService : ILetterService
    {
    private static readonly char[] Consonants = ['b', 'c', 'd', 'f', 'g', 'h', 'j', 'k', 'l', 'm','n', 'ñ', 'p','q','r','s','t','v','w','x','y','z'];
    private static readonly char[] Vowels = ['a', 'e', 'i', 'o', 'u'];
    public const int MaxSize = 7;
    public char[] GetTodayLetters()
    {
        var numberOfVowels = Random.Shared.Next(2, Vowels.Length);
        var numberOfConsonants = MaxSize - numberOfVowels;

        var letters = new List<char>();

        for (var i = 0; i < numberOfVowels; i++)
        {
            letters.Add(GetVowel());
        }

        for (var i = 0; i < numberOfConsonants; i++)
        {
            letters.Add(GetConsonant());
        }
        return  letters.ToArray();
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