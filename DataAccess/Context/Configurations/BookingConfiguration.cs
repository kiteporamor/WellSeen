using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Context.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<BookingDb>
{
    public void Configure(EntityTypeBuilder<BookingDb> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();
        
        builder.HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasOne(b => b.Ticket)
            .WithOne(t => t.Booking)
            .HasForeignKey<BookingDb>(b => b.TicketId)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasOne(b => b.BookingHistory)
            .WithOne(bh => bh.Booking)
            .HasForeignKey<BookingHistoryDb>(bh => bh.BookingId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}