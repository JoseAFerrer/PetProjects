using Microsoft.AspNetCore.Mvc;
using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Presentation;

[ApiController]
[Route("/api/v1/letters")]
public class LettersController(ILetterRepository letterRepo) : ControllerBase
{
    [HttpGet]
    [Route("today")]
    public async Task<ActionResult<DayLetters>> GetLetters()
    {
        var todayLetters = await letterRepo.GetTodayLetters();
        return todayLetters;
    }
}