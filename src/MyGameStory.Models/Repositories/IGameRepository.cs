using MyGameStory.Models.Entities;

namespace MyGameStory.Models.Repositories;

public interface IGameRepository
{
    Task<List<Game>> GetAllGames();
    Task<Game> GetByIdAsync(Guid id, CancellationToken ct);
    Task CreateAsync(Game game, CancellationToken ct);
    Task UpdateAsync(Game game, CancellationToken ct);
}