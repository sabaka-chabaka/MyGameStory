using Microsoft.EntityFrameworkCore;
using MyGameStory.Models.Entities;
using MyGameStory.Models.Repositories;

namespace MyGameStory.Data.Repositories;

public class GameRepository(AppDbContext db) : IGameRepository
{
    public async Task<List<Game>> GetAllGames()
    {
        return await db.Games.Include(g => g.DailyHours).ToListAsync();
    }

    public async Task<Game> GetByIdAsync(Guid id, CancellationToken ct)
    {
        return await db.Games.Include(g => g.DailyHours).FirstOrDefaultAsync(x => x.Id == id, ct) ??
            throw new InvalidOperationException($"Game with id {id} not found");
    }

    public async Task CreateAsync(Game game, CancellationToken ct)
    {
        await db.Games.AddAsync(game, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Game game, CancellationToken ct)
    {
        db.Games.Update(game);
        await db.SaveChangesAsync(ct);
    }
}