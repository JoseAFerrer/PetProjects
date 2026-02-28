using Newtonsoft.Json;
using Quartz;
using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Infrastructure.Quartz;

namespace SpellingBee.Api.Application.Jobs;

public class ResetJob(
    ResetConfig resetConfig,
    ILetterService letterService,
    IWordService wordService,
    ILetterRepository letterRepo,
    IWordRepository wordRepo,
    IFileRepository fileRepository,
    ILogger<ResetJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var isResetNeeded = IsResetNeeded();
        if (!isResetNeeded) return;

        var todayLetters = letterService.GetSevenLetters();
        var todayWords = await wordService.GetWordsForLetters(todayLetters);
        
        await letterRepo.SaveDayLetters(todayLetters);
        await wordRepo.SaveTodayWords(todayWords);

        logger.LogInformation("Reset job executed. Today's letters are: {letters}", todayLetters);
        logger.LogInformation("Reset job executed. Today's words are: {w}", JsonConvert.SerializeObject(todayWords.WordsAndScores));
    }

    private bool IsResetNeeded()
    {
        var isResetNeeded = false;
        if (resetConfig.ShouldResetAlways) return true;
        if (!fileRepository.DoesLetterFileForTodayExist()) isResetNeeded = true;
        return isResetNeeded;
    }
}