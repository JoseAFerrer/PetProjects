using Microsoft.AspNetCore.Mvc;
using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Domain;

namespace SpellingBee.Api.Presentation;

[ApiController]
[Route("/api/v1/words")]
public class WordController(
    IWordService wordService,
    IWordRepository wordRepo,
    ILetterRepository letterRepo,
    IUserScoreRepository userScoreRepo) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<SendWordResponse>> SendWord([FromBody] string word)
    {
        var spellingResult = await wordService.CheckSpelling(word);
        var userScoreForToday = await userScoreRepo.GetUserScoreForToday();
        if (!spellingResult.Valid)
        {
            return spellingResult.ToReponse(userScoreForToday.FoundWords);
        }

        var dayLetters = await letterRepo.GetTodayLetters();
        var dayWords = await wordRepo.GetTodayWords();
        var userScoreForToday = await userScoreRepo.GetUserScoreForToday();
        
        var existingWordResult = await wordService.CheckValidWord(word, userScoreForToday.FoundWords, dayWords);
        if (!existingWordResult.Valid)
        {
            return new SendWordResponse(existingWordResult.Valid, existingWordResult.WordResult.ToString(), 0);
        }

        var correctWord = new DailyWord(word, dayLetters);
        userScoreForToday.FoundWords.AddWord(correctWord);
        await userScoreRepo.SaveUserScoreForToday(userScoreForToday);
        
        return new SendWordResponse(existingWordResult.Valid, existingWordResult.WordResult.ToString(), existingWordResult.Score ?? 0);
    }
    
    [HttpPost]
    [Route("save")]
    public async Task<ActionResult<bool>> SaveWordsManually([FromBody] string word)
    {
        var dayLetters = await letterRepo.GetTodayLetters();
        var words = new DailyWords([word], dayLetters);
        await wordRepo.SaveTodayWords(words);
        return true;
    }
}