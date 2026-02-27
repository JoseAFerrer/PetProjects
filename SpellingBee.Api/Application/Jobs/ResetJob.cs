using Quartz;
using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Infrastructure.Quartz;

namespace SpellingBee.Api.Application.Jobs;

public class ResetJob(ResetConfig resetConfig, ILetterService letterService, IWordService wordService ) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        var isResetNeeded = true; // resetConfig.ShouldResetAlways;

        if (!isResetNeeded) return;

        var todayLetters = letterService.GetLetters();
        

    }
}