namespace SpellingBee.Api.Presentation;

public record SendWordResponse(bool Valid, string WordError, int WordScore);

public enum WordResult
{
    Success,
    TooShort,
    HasWrongLetters,
    DoesNotContainCentralLetter,
    AlreadyInList,
    DoesNotExist
}
