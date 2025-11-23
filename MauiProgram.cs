using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using LmaApp.Data;
using LmaApp.Interfaces;
using LmaApp.Services;
using LmaApp.ViewModels;
using LmaApp.Views;

namespace LmaApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "notes.db3");
        builder.Services.AddDbContext<NotesDbContext>(options =>
            options.UseSqlite($"Data Source={dbPath}"));

        builder.Services.AddScoped<INoteService, NoteService>();

        builder.Services.AddTransient<NotesViewModel>();
        builder.Services.AddTransient<NotesPage>();

        return builder.Build();
    }
}
