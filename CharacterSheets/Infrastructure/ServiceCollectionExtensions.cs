using CharacterSheets.Services;
using Microsoft.OpenApi.Models;
using SmartAppsettings;

namespace CharacterSheets.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static void AddCustomServices(this IServiceCollection s)
    {
        s.AddTransient<ICharacterService, CharacterService>();
        
        s.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "Character Sheets", Description = "Keep track of your friends!", Version = "v1" });
        });
    }
    
    public static void AddConfigurationFromSettings(this WebApplicationBuilder builder)
    {
        var services = builder.Services;
        var configuration = builder.Configuration;
        
        // var mediaPathConfiguration = new MediaPathConfiguration();
        // configuration.Bind(nameof(MediaPathConfiguration), mediaPathConfiguration);
        // services.AddSingleton(mediaPathConfiguration);
        
        services.CheckForEmptyOrNullConfigurations();
    }
}