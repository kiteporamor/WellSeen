using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Context.Configurations;

public class SessionSeatConfiguration : IEntityTypeConfiguration<SessionSeatDb>
{
    public void Configure(EntityTypeBuilder<SessionSeatDb> builder)
    {
        builder.HasKey(ss => ss.Id);
        builder.Property(ss => ss.Id).ValueGeneratedNever();
        
        builder.HasOne(ss => ss.Ticket)
            .WithOne(t => t.SessionSeat)
            .HasForeignKey<TicketDb>(t => t.SessionSeatId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}