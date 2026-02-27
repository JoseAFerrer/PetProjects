using Quartz;
using SpellingBee.Api.Application.Jobs;

namespace SpellingBee.Api.Infrastructure.Quartz;

// TODO: move this to infrastructure and make it generic? In this way more projects could reuse it
public static class QuartzExtensions
{
    public static void AddQuartzJobs(this IServiceCollection services, IConfiguration? configuration)
    {
        var resetConfig = new ScheduledResetConfig();

        if (configuration is not null)
        {
            configuration.Bind(nameof(ScheduledResetConfig), resetConfig);
            services.AddSingleton(resetConfig);
        }

        services
            .AddQuartz(quartz =>
            {
                quartz.AddQuartzJobAtStartup<ResetJob>(resetConfig);
            })
            .AddQuartzHostedService(opts =>
                opts.WaitForJobsToComplete = true);
    }

    private static IServiceCollectionQuartzConfigurator AddQuartzJob<T>(
        this IServiceCollectionQuartzConfigurator quartzConfigurator,
        IJobConfiguration jobConfig) where T : IJob
    {
        var jobKey = GetJobKey(jobConfig);
        var configurator = quartzConfigurator
            .AddJob<T>(opts => opts.WithIdentity(jobKey))
            .AddTrigger(opts => opts
                .ForJob(jobKey)
                .WithIdentity($"{jobKey.Name}-trigger")
                .WithCronSchedule(jobConfig.Schedule));
        return configurator;
    }

    private static IServiceCollectionQuartzConfigurator AddQuartzJobAtStartup<T>(
        this IServiceCollectionQuartzConfigurator quartzConfigurator,
        IJobConfiguration jobConfig) where T : IJob
    {
        quartzConfigurator.AddQuartzJob<T>(jobConfig)
            .AddTrigger(triggerConfig =>
            {
                var jobKey = GetJobKey(jobConfig);
                triggerConfig.ForJob(jobKey)
                    .WithIdentity($"{jobKey.Name}-startup-trigger")
                    .WithSimpleSchedule();
            });

        return quartzConfigurator;
    }

    private static JobKey GetJobKey(IJobConfiguration configuration)
    {
        return new JobKey(configuration.JobName);
    }
}