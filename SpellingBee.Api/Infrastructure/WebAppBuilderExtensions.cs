using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Infrastructure.Quartz;

namespace SpellingBee.Api.Infrastructure;

public static class WebAppBuilderExtensions
{
    public static void AddServices(this WebApplicationBuilder webApplicationBuilder)
    {
        var services = webApplicationBuilder.Services;
        services.AddOpenApi();

        services.AddControllers();
        services.AddHealthChecks();

        services.AddTransient<ILetterService, LetterService>();
        services.AddTransient<ILetterRepository, LetterRepository>();
        services.AddTransient<IWordService, WordService>();
        services.AddTransient<IWordRepository, WordRepository>();
        services.AddTransient<IUserScoreRepository, UserScoreRepository>();

        services.AddQuartzJobs(webApplicationBuilder.Configuration);
    }
}