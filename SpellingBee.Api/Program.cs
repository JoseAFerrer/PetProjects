using SpellingBee.Api.Application.Repository;
using SpellingBee.Api.Application.UseCases;
using SpellingBee.Api.Infrastructure.Quartz;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

var services = builder.Services;
services.AddOpenApi();

services.AddControllers();
services.AddHealthChecks();


services.AddTransient<IFileRepository, FileRepository>();
services.AddTransient<ILetterService, LetterService>();
services.AddTransient<ILetterRepository, LetterRepository>();
services.AddTransient<IWordService, WordService>();
services.AddTransient<IWordRepository, WordRepository>();
services.AddTransient<IUserScoreRepository, UserScoreRepository>();

services.AddQuartzJobs(builder.Configuration);



var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRouting();
app.MapControllerRoute(
    "default",
    "{controller=Home}/{action=Index}/{id?}");
app.MapHealthChecks("/health");



app.Run();
