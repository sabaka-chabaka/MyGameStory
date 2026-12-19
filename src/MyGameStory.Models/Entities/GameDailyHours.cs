namespace MyGameStory.Models.Entities;

public class GameDailyHours
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public int Hours { get; set; }

    public int GameId { get; set; }
    public Game Game { get; set; } = null!;
}

