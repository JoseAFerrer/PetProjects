namespace SpellingBee.Api.Presentation;

public record SendWordResponse(bool Valid, string WordError, int WordScore);

public enum WordError
{
    NoError,
    TooShort,
    AlreadyInList,
    HasWrongLetters,
    DoesNotContainCentralLetter,
}
