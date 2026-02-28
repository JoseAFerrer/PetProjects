using SpellingBee.Api.Application.UseCases;

namespace SpellingBee.Api.Domain;

public class DailyWords
{
    public DailyWords()
    {
        
    }
    public DailyWords(List<string> words, DayLetters letters)
    {
        foreach (var word in words)
        {
            var dWord = new DailyWord(word);
            dWord.SetScore(letters);
            AddWord(dWord);
        }

        SetUnaccentedWords();
    }

    public void AddWord(DailyWord dWord)
    {
        WordsAndScores.Add(dWord.Word, dWord.Score);
    }

    public Dictionary<string, int> WordsAndScores { get; set; } = [];
    public Dictionary<string, string> Unaccented { get; set; } = [];

    private void SetUnaccentedWords()
    {
        var mainWords = WordsAndScores.Keys.ToHashSet();
        var withoutAccents = mainWords
            .Where(x => x.ContainsAny(LetterService.AccentedVowels))
            .Select(x => (x
                .Replace(LetterService.AccentedVowels[0], LetterService.Vowels[0])
                .Replace(LetterService.AccentedVowels[1], LetterService.Vowels[1])
                .Replace(LetterService.AccentedVowels[2], LetterService.Vowels[2])
                .Replace(LetterService.AccentedVowels[3], LetterService.Vowels[3])
                .Replace(LetterService.AccentedVowels[4], LetterService.Vowels[4]), x)
        );
        
        Unaccented = withoutAccents.ToDictionary();
    }
}

public class DailyWord
{
    public DailyWord(string word)
    {
        Word = word;
    }
    
    public DailyWord(string word, DayLetters letters)
    {
        Word = word; 
        SetScore(letters);
    }
    public string Word { get; set; }
    public int Score { get; set; }
    
    public void SetScore(DayLetters letters)
    {
        var score = Word.Length - 3;
        if (letters.All(Word.Contains))
        {
            score *= 2;
        }
        
        Score = score;
    }
}