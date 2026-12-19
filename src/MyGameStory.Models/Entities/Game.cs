namespace MyGameStory.Models.Entities;

public class Game
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PhotoPath { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public GameStatus Status { get; set; } = GameStatus.NotStarted;
    public string ExePath { get; set; } = string.Empty;
    public int Hours { get; set; }
    public int Minutes { get; set; }
    public ICollection<GameDailyHours> DailyHours { get; set; } = new List<GameDailyHours>();
}