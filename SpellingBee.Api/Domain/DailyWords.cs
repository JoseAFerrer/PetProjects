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
    }

    public void AddWord(DailyWord dWord)
    {
        WordsAndScores.Add(dWord.Word, dWord.Score);
    }

    public Dictionary<string, int> WordsAndScores { get; set; } = [];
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