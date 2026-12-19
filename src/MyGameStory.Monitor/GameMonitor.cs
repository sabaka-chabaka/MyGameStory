using System.Diagnostics;
using MyGameStory.Models.Entities;
using MyGameStory.Models.Repositories;

namespace MyGameStory.Monitor;

public class GameMonitor(IGameRepository gameRepository)
{
    public async Task CheckGames(CancellationToken ct)
    {
        var games = await gameRepository.GetAllGames();
        var processes = Process.GetProcesses();
        var activeProcesses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var process in processes)
        {
            try
            {
                var fullPath = process.MainModule?.FileName;
        
                if (!string.IsNullOrEmpty(fullPath))
                {
                    activeProcesses.Add(fullPath);
                }
            }
            catch { /* skip */ }
            finally 
            { 
                process.Dispose(); 
            }
        }

        foreach (var game in games.Where(g => activeProcesses.Contains(g.ExePath)))
        {
            await AddTime(game, ct);
        }
    }

    internal async Task AddTime(Game game, CancellationToken ct)
    {
        if (game.Minutes == 59)
        {
            game.Hours++;
            game.Minutes = 0;
            var today = DateOnly.FromDateTime(DateTime.Today);
            var todayHours = game.DailyHours.FirstOrDefault(h => h.Date == today);
            if (todayHours is not null)
            {
                todayHours.Hours++;
            }
            else
            {
                game.DailyHours.Add(new GameDailyHours
                {
                    Id = Guid.NewGuid(),
                    Date = today,
                    Hours = 1,
                    Game = game,
                    GameId = game.Id
                });
            }
        }
        else
        {
            game.Minutes++;
        }
        
        await gameRepository.UpdateAsync(game, ct);
    }
}
