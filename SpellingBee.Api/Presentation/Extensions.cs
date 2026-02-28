using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Domain;
using SpellingBee.Api.Presentation.Dtos;

namespace SpellingBee.Api.Presentation;

public static class Extensions
{
    public static SendWordResponse ToReponse(this ValidateWordResult validateWordResult, DailyWords foundWords)
    {
        return new SendWordResponse(
            validateWordResult.Valid,
            validateWordResult.WordResult.ToString(),
            validateWordResult.Score ?? 0,
            foundWords.WordsAndScores.Keys.ToArray());
    }
}