using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Context.Configurations;

public class TicketConfiguration : IEntityTypeConfiguration<TicketDb>
{
    public void Configure(EntityTypeBuilder<TicketDb> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        
        builder.HasOne(t => t.Booking)
            .WithOne(b => b.Ticket)
            .HasForeignKey<BookingDb>(b => b.TicketId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}