namespace SpellingBee.Api.Domain;

public class DayLetters : List<char>
{
    public override string ToString()
    {
        return string.Join(string.Empty, this);
    }
};