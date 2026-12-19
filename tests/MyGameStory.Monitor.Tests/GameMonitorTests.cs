using MyGameStory.Models.Entities;
using MyGameStory.Models.Repositories;

namespace MyGameStory.Monitor.Tests;

public class GameMonitorTests
{
    private class FakeGameRepository : IGameRepository
    {
        public List<Game> UpdatedGames { get; } = new();

        public Task<List<Game>> GetAllGames() => Task.FromResult(new List<Game>());
        public Task<Game> GetByIdAsync(Guid id, CancellationToken ct) => throw new NotImplementedException();
        public Task CreateAsync(Game game, CancellationToken ct) => throw new NotImplementedException();

        public Task UpdateAsync(Game game, CancellationToken ct)
        {
            UpdatedGames.Add(game);
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task AddTime_WhenMinutesLessThan59_IncrementsMinutes()
    {
        var repo = new FakeGameRepository();
        var monitor = new GameMonitor(repo);
        var game = new Game
        {
            Id = Guid.NewGuid(),
            Hours = 5,
            Minutes = 30
        };

        await monitor.AddTime(game, CancellationToken.None);

        Assert.Equal(31, game.Minutes);
        Assert.Equal(5, game.Hours);
        Assert.Empty(game.DailyHours);
        Assert.Single(repo.UpdatedGames);
    }

    [Fact]
    public async Task AddTime_WhenMinutesIs59_CreatesDailyHoursWithOneHour()
    {
        var repo = new FakeGameRepository();
        var monitor = new GameMonitor(repo);
        var game = new Game
        {
            Id = Guid.NewGuid(),
            Hours = 10,
            Minutes = 59
        };

        await monitor.AddTime(game, CancellationToken.None);

        Assert.Equal(0, game.Minutes);
        Assert.Equal(11, game.Hours);
        Assert.Single(game.DailyHours);

        var daily = game.DailyHours.First();
        Assert.NotEqual(Guid.Empty, daily.Id);
        Assert.Equal(DateOnly.FromDateTime(DateTime.Today), daily.Date);
        Assert.Equal(1, daily.Hours);
        Assert.Equal(game.Id, daily.GameId);
    }

    [Fact]
    public async Task AddTime_WhenDailyHoursAlreadyExistsForToday_IncrementsExistingDailyHours()
    {
        var repo = new FakeGameRepository();
        var monitor = new GameMonitor(repo);
        var today = DateOnly.FromDateTime(DateTime.Today);
        var game = new Game
        {
            Id = Guid.NewGuid(),
            Hours = 20,
            Minutes = 59,
            DailyHours = new List<GameDailyHours>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Date = today,
                    Hours = 3
                }
            }
        };

        await monitor.AddTime(game, CancellationToken.None);

        Assert.Equal(0, game.Minutes);
        Assert.Equal(21, game.Hours);
        Assert.Single(game.DailyHours);

        var daily = game.DailyHours.First();
        Assert.Equal(4, daily.Hours);
    }
}
