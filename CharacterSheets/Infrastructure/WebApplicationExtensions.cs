namespace CharacterSheets.Infrastructure;

public static class WebApplicationExtensions
{public static void UseSwaggerAndOthers(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Character Sheet V1");
        });
    }
    
}