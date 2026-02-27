using System.Runtime.InteropServices;

namespace SpellingBee.Api.Domain;

public class DayLetters : List<char>
{
    public override string ToString()
    {
        return string.Join(string.Empty, this);
    }

    public static DayLetters FromString(string letters)
    {
        var dayLetters = new DayLetters();
        dayLetters.AddRange(letters);
        return dayLetters;
    }
};