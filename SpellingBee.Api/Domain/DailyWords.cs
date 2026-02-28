using Newtonsoft.Json;
using SpellingBee.Api.Application.UseCases;

namespace SpellingBee.Api.Domain;

public class DailyWords
{
    public DailyWords() { }
    public DailyWords(List<string> words, DayLetters letters)
    {
        foreach (var word in words)
        {
            var dWord = new DailyWord(word, letters);
            dWord.SetScore(letters);
            AddWord(dWord);
        }
    }

    public void AddWord(DailyWord dWord)
    {
        WordsAndScores.Add(dWord.Word, dWord);
    }

    public Dictionary<string, DailyWord> WordsAndScores { get; set; } = [];
}

public class DailyWord
{
    [JsonConstructor]
    public DailyWord() { }
    public DailyWord(string word, DayLetters letters)
    {
        Word = word;
        Unaccented = RemoveAccents(word);
        SetScore(letters);
    }
    public string Word { get; set; }
    public string Unaccented { get; set; }
    public int Score { get; set; }
    public bool IsAccented => Word != Unaccented;
    
    public void SetScore(DayLetters letters)
    {
        var score = Word.Length - 3;
        if (letters.All(Word.Contains))
        {
            score *= 2;
        }
        
        Score = score;
    }

    private static string RemoveAccents(string word)
    {
        if (!word.ContainsAny(LetterService.AccentedVowels))
        {
            return word;
        }

        return word
            .Replace(LetterService.AccentedVowels[0], LetterService.Vowels[0])
            .Replace(LetterService.AccentedVowels[1], LetterService.Vowels[1])
            .Replace(LetterService.AccentedVowels[2], LetterService.Vowels[2])
            .Replace(LetterService.AccentedVowels[3], LetterService.Vowels[3])
            .Replace(LetterService.AccentedVowels[4], LetterService.Vowels[4]);
    }
}