using CharacterSheets.Services;
using Microsoft.OpenApi.Models;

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
}