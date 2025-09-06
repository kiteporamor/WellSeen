using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Context.Configurations;

public class MovieConfiguration : IEntityTypeConfiguration<MovieDb>
{
    public void Configure(EntityTypeBuilder<MovieDb> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedNever();
        
        builder.HasOne(m => m.Session)
            .WithOne(s => s.Movie)
            .HasForeignKey<SessionDb>(s => s.MovieId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}