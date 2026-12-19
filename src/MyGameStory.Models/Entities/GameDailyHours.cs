namespace MyGameStory.Models.Entities;

public class GameDailyHours
{
    public Guid Id { get; set; }
    public DateOnly Date { get; set; }
    public int Hours { get; set; }

    public Guid GameId { get; set; }
    public Game Game { get; set; } = null!;
}

