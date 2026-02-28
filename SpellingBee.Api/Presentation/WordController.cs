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
    public async Task<ActionResult<SendWordResponse>> SendWord([FromBody] string word)
    {
        var spellingresult = await wordService.CheckSpelling(word);
        if (!spellingresult.Valid)
        {
            return new SendWordResponse(spellingresult.Valid, spellingresult.WordError.ToString(), 0);
        }
        
        var existingWordResult = await wordService.CheckValidWord(word, new DailyWords(), new DailyWords());

        return new SendWordResponse(existingWordResult.Valid, existingWordResult.WordError.ToString(), existingWordResult.Score ?? 0);
    }
    
    [HttpPost]
    [Route("save")]
    public async Task<ActionResult<bool>> SaveWordsManually([FromBody] string word)
    {
        var words = new DailyWords();
        words.WordsAndScores.Add(word, 0);
        await wordRepository.SaveTodayWords(words);
        return true;
    }
}