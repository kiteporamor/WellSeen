using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Context.Configurations;

public class CinemaConfiguration : IEntityTypeConfiguration<CinemaDb>
{
    public void Configure(EntityTypeBuilder<CinemaDb> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        
        builder.HasMany(c => c.Halls)
            .WithOne(h => h.Cinema)
            .HasForeignKey(h => h.CinemaId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(c => c.Admins)
            .WithOne(h => h.Cinema)
            .HasForeignKey(h => h.CinemaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}