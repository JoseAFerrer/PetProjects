using System.Reflection;
using CharacterSheets.Character;
using CharacterSheets.Infrastructure;
using CharacterSheets.Models;
using Infrastructure.RavenDb;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


// Add config classes to the container.
builder.AddConfigurationFromSettings();
builder.Services.AddCustomServices();

// Add services to the container.
await builder.Services.AddRavenDb(builder.Configuration, true, null, !builder.Environment.IsDevelopment(), [Assembly.GetAssembly(typeof(Character))]);


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.UseSwaggerAndOthers();

app.Run();