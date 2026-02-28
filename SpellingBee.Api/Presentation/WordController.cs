using Microsoft.AspNetCore.Mvc;
using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Presentation;

[ApiController]
[Route("/api/v1/words")]
public class WordController(IWordService wordService, IWordRepository wordRepository) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<bool>> SendWord([FromBody] string word)
    {
        return await wordService.ValidateWord(word);
    }
    
    [HttpPost]
    [Route("save")]
    public async Task<ActionResult<bool>> SaveWordsManually([FromBody] string word)
    {
        var words = new List<DailyWord>(){new DailyWord(){Word = word}};
        await wordRepository.SaveTodayWords(words);
        return true;
    }
}