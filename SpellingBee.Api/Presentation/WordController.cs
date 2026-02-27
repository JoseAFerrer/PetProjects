using Microsoft.AspNetCore.Mvc;
using SpellingBee.Api.Application.UseCases;

namespace SpellingBee.Api.Presentation;

[ApiController]
[Route("/api/v1/words")]
public class WordController(IWordService wordService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<bool>> SendWord([FromBody] string word)
    {
        return await wordService.ValidateWord(word);
    }
}