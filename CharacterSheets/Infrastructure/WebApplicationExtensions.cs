namespace CharacterSheets.Infrastructure;

public static class WebApplicationExtensions
{public static void MapCustomEndpoints(this WebApplication app)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Character Sheet V1");
        });
        
        app.MapGet("/", () => "Hello World");
        app.MapGet("/todo", () => new { Item = "Water plants", Complete = "false" });
        app.MapGet("/users/{userId}/books/{bookId}", (int userId, int bookId) => $"The user id is {userId} and book id is {bookId}");

    }
    
}