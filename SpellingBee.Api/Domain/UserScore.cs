namespace SpellingBee.Api.Domain;

public class UserScore
{
    public DateTime DateOnly { get; set; } = DateTimeOffset.UtcNow.UtcDateTime.Date;
    public DailyWords FoundWords { get; set; } = new();
    public int CurrentScore  => FoundWords.TotalScore;
}