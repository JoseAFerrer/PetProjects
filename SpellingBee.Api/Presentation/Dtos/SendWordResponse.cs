namespace SpellingBee.Api.Presentation;

public record SendWordResponse(bool Valid, string WordError, int WordScore);

public enum WordError
{
    NoError,
    TooShort,
    HasWrongLetters,
    DoesNotContainCentralLetter,
    AlreadyInList,
    DoesNotExist
}
