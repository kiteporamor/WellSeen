using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Context.Configurations;

public class AdminConfiguration : IEntityTypeConfiguration<AdminDb>
{
    public void Configure(EntityTypeBuilder<AdminDb> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        
        builder.HasOne(a => a.Cinema)
            .WithMany(c => c.Admins)
            .HasForeignKey(a => a.CinemaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
