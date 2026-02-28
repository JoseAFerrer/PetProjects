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
            var score = word.Length - 3;
            if (letters.All(l => word.Contains(l)))
            {
                score *= 2;
            }
            
            WordsAndScores.Add(word, score);
        }
    }
    public Dictionary<string, int> WordsAndScores { get; set; } = [];
}