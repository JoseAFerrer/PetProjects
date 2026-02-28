namespace SpellingBee.Api.Presentation.Dtos;

public record SendWordResponse(bool Valid, string WordError, Scores Scores, string[] FoundWords);

public class Scores
{
    public Scores(int maxPossible, int currentScore)
    {
        EarnedWithWord = 0;
        MaxPossible = maxPossible;
        CurrentScore = currentScore;
        PercentOfTotal = 100 * currentScore / maxPossible;
    }
    
    public Scores(int earnedWithWord, int maxPossible, int currentScore)
    {
        EarnedWithWord = earnedWithWord;
        MaxPossible = maxPossible;
        CurrentScore = currentScore;
        PercentOfTotal = 100 * currentScore / maxPossible;
    }
    public int EarnedWithWord { get; set; }
    public int MaxPossible { get; set; }
    public int CurrentScore { get; set; }
    public double PercentOfTotal { get; set; }
}

public enum WordResult
{
    Success,
    TooShort,
    HasWrongLetters,
    DoesNotContainCentralLetter,
    AlreadyInList,
    DoesNotExist
}
