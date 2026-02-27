using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SpellingBee.Application.UseCases;

namespace SpellingBee.Presentation;

[ApiController]
[Route("/api/v1/letters")]
public class LettersController(LetterService letterService) : ControllerBase
{
    [HttpGet]
    [Route("today")]
    public ActionResult<char[]> GetLetters()
    {
        var todayLetters = letterService.GetTodayLetters();
        return todayLetters;
    }
}