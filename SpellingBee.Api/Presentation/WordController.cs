using Microsoft.AspNetCore.Mvc;
using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Domain;
using SpellingBee.Api.Presentation.Dtos;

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
        var dayWords = await wordRepo.GetTodayWords();
        var spellingResult = await wordService.CheckSpelling(word);
        var userScoreForToday = await userScoreRepo.GetUserScoreForToday();
        var emptyScores = new Scores(dayWords.TotalScore, userScoreForToday.CurrentScore);
        
        if (!spellingResult.Valid)
        {
            return spellingResult.ToReponse(emptyScores, userScoreForToday.FoundWords);
        }
        
        var wordExistsResult = wordService.CheckValidWord(word, userScoreForToday.FoundWords, dayWords);
        if (!wordExistsResult.Valid || wordExistsResult.Score is null)
        {
            return wordExistsResult.ToReponse(emptyScores, userScoreForToday.FoundWords);
        }

        foreach (var validWord in wordExistsResult.ValidWords)
        { 
            userScoreForToday.FoundWords.AddWord(validWord);
        }
        await userScoreRepo.SaveUserScoreForToday(userScoreForToday);
        var scores = new Scores((int)wordExistsResult.Score, dayWords.TotalScore, userScoreForToday.CurrentScore);
        
        return wordExistsResult.ToReponse(scores, userScoreForToday.FoundWords);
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