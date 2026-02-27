namespace SpellingBee.Api.Infrastructure.Quartz;

public class ScheduledResetConfig : IJobConfiguration
{
    public string Schedule { get; set; } = "0 1 0 * * ?";
    public string JobName { get; set; } = nameof(ScheduledResetConfig);
    public bool ShouldResetAlways { get; set; } = false;
}