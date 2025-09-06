using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Context.Configurations;

public class SessionConfiguration : IEntityTypeConfiguration<SessionDb>
{
    public void Configure(EntityTypeBuilder<SessionDb> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        
        builder.HasMany(s => s.SessionSeats)
            .WithOne(ss => ss.Session)
            .HasForeignKey(ss => ss.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasMany(s => s.Tickets)
            .WithOne(t => t.Session)
            .HasForeignKey(t => t.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}