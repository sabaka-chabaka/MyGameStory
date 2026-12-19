using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGameStory.Models.Entities;

namespace MyGameStory.Data.Configurations;

public class GameDailyHoursConfiguration : IEntityTypeConfiguration<GameDailyHours>
{
    public void Configure(EntityTypeBuilder<GameDailyHours> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.GameId, x.Date })
            .IsUnique();

        builder.HasOne(x => x.Game)
            .WithMany(g => g.DailyHours)
            .HasForeignKey(x => x.GameId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}