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
    IWordRepository wordRepository,
    ILogger<ResetJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var isResetNeeded = true; // resetConfig.ShouldResetAlways;

        if (!isResetNeeded) return;

        var todayLetters = letterService.GetLetters();
        var todayWords = wordService.GetWordsWithLetters(todayLetters);
        
        await letterRepo.SaveDayLetters(todayLetters);

        var lett = await letterRepo.GetTodayLetters();
        logger.LogInformation("Reset job executed. Today's letters are: {letters}", lett);
    }
}