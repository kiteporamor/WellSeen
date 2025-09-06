using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Context.Configurations;

public class SeatConfiguration : IEntityTypeConfiguration<SeatDb>
{
    public void Configure(EntityTypeBuilder<SeatDb> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        
        builder.HasMany(s => s.SessionSeats)
            .WithOne(ss => ss.Seat)
            .HasForeignKey(ss => ss.SeatId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}