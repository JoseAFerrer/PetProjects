using System.Runtime.InteropServices;

namespace SpellingBee.Api.Domain;

public class DayLetters : List<char>
{
    public char GetCentralLetter() => this[0];
    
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
    
    public static DayLetters FromChars(List<char> letters)
    {
        var dayLetters = new DayLetters();
        dayLetters.AddRange(letters);
        return dayLetters;
    }
};