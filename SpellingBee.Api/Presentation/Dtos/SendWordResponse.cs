namespace SpellingBee.Api.Presentation.Dtos;

public record SendWordResponse(bool Valid, string WordError, int WordScore, string[] FoundWords);

public enum WordResult
{
    Success,
    TooShort,
    HasWrongLetters,
    DoesNotContainCentralLetter,
    AlreadyInList,
    DoesNotExist
}
