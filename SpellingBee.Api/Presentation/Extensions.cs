using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Domain;
using SpellingBee.Api.Presentation.Dtos;

namespace SpellingBee.Api.Presentation;

public static class Extensions
{
    public static SendWordResponse ToReponse(this ValidateWordResult validateWordResult, Scores scores, DailyWords foundWords)
    {
        return new SendWordResponse(
            validateWordResult.Valid,
            validateWordResult.WordResult.ToString(),
            scores,
            foundWords.WordsAndScores.Keys.ToArray());
    }
}