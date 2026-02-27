using Microsoft.AspNetCore.Mvc;
using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Presentation;

[ApiController]
[Route("/api/v1/letters")]
public class LettersController(ILetterService letterService) : ControllerBase
{
    [HttpGet]
    [Route("today")]
    public ActionResult<DayLetters> GetLetters()
    {
        var todayLetters = letterService.GetLetters();
        return todayLetters;
    }
}