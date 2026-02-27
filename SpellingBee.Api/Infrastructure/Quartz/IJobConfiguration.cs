namespace SpellingBee.Api.Infrastructure.Quartz;

public class IJobConfiguration
{
    public string Schedule { get; set; }
    public string JobName { get; set; }
}