using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyGameStory.Data;
using MyGameStory.Data.Repositories;
using MyGameStory.Models.Repositories;
using MyGameStory.UI.ViewModels;
using MyGameStory.UI.Views;

namespace MyGameStory.UI;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var provider = ConfigureServices();

            using (var scope = provider.CreateScope())
            {
                scope.ServiceProvider.GetRequiredService<AppDbContext>()
                    .Database.Migrate();
            }

            desktop.MainWindow = new MainWindow
            {
                DataContext = provider.GetRequiredService<MainViewModel>(),
            };

            desktop.Exit += (_, _) => provider.Dispose();
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static ServiceProvider ConfigureServices()
    {
        var dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "MyGameStory");
        Directory.CreateDirectory(dir);

        var services = new ServiceCollection();

        services.AddDbContextFactory<AppDbContext>(o =>
            o.UseSqlite($"Data Source={Path.Combine(dir, "games.db")}"));
        services.AddScoped<IGameRepository, GameRepository>();
        services.AddTransient<MainViewModel>();

        return services.BuildServiceProvider(
            new ServiceProviderOptions { ValidateScopes = true });
    }
}