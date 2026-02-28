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
    public int TotalScore => WordsAndScores.Sum(x => x.Value.Score);
}