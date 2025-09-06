using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Context.Configurations;

public class BookingHistoryConfiguration : IEntityTypeConfiguration<BookingHistoryDb>
{
    public void Configure(EntityTypeBuilder<BookingHistoryDb> builder)
    {
        builder.HasKey(bh => bh.Id);
        builder.Property(bh => bh.Id).ValueGeneratedNever();
        
        builder.HasOne(bh => bh.Session)
            .WithOne(s => s.BookingHistory)
            .HasForeignKey<BookingHistoryDb>(bh => bh.SessionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}