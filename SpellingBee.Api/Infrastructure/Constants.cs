namespace SpellingBee.Api.Infrastructure;

public class Constants
{
    public class Paths
    { 
        public const string Letter = "Infrastructure/Data/Letters/"; 
        public const string Word = "Infrastructure/Data/Words/";
        public const string User = "Infrastructure/Data/User/";
        public const string Dictionary = "Infrastructure/Data/wordsLight.txt";
    }
    public const string DateFormat = "yyyy-MM-dd";
    public const int MinWordLength = 4;
}