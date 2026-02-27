namespace SpellingBee.Api.Infrastructure.Quartz;

public class ResetConfig : IJobConfiguration
{
    public string Schedule { get; set; } = "0 1 0 * * ?";
    public string JobName { get; set; } = nameof(ResetConfig);
    public bool ShouldResetAlways { get; set; } = false;
}