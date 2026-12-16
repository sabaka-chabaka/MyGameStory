using System;
using System.Collections.Generic;
using System.Text;

namespace MyGameStory.Models
{
    public class Game
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
        public int Rating { get; set; } = 0;
        public string Comment { get; set; } = string.Empty;
        public GameStatus Status { get; set; } = GameStatus.NotStarted;
        public string PathToExe { get; set; } = string.Empty;
    }
}
