using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyGameStory.Models.Entities;

namespace MyGameStory.Data.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("Games");

        builder.HasKey(g => g.Id);
        builder.Property(g => g.Id)
            .ValueGeneratedNever();

        builder.Property(g => g.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(g => g.Description)
            .IsRequired()
            .HasMaxLength(2000)
            .HasDefaultValue(string.Empty);

        builder.Property(g => g.PhotoPath)
            .IsRequired()
            .HasMaxLength(500)
            .HasDefaultValue(string.Empty);

        builder.Property(g => g.Rating)
            .IsRequired()
            .HasDefaultValue(0);
        
        builder.Property(g => g.Hours)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(g => g.Minutes)
            .IsRequired()
            .HasDefaultValue(0);
        
        builder.Property(g => g.DailyHours)
            .IsRequired();

        builder.Property(g => g.Comment)
            .IsRequired()
            .HasMaxLength(2000)
            .HasDefaultValue(string.Empty);

        builder.Property(g => g.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(32)
            .HasDefaultValue(GameStatus.NotStarted);

        builder.Property(g => g.ExePath)
            .IsRequired()
            .HasMaxLength(500)
            .HasDefaultValue(string.Empty);

        builder.HasIndex(g => g.Title);
    }
}