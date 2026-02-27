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
    public Task Execute(IJobExecutionContext context)
    {
        var isResetNeeded = true; // resetConfig.ShouldResetAlways;

        if (!isResetNeeded) return Task.CompletedTask;

        var todayLetters = letterService.GetLetters();
        var todayWords = wordService.GetWordsWithLetters(todayLetters);
        
        letterRepo.SaveDayLetters(todayLetters);
        
        logger.LogInformation("Reset job executed");
        return Task.CompletedTask;
    }
}