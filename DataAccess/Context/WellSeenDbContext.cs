using DataAccess.Context.Configurations;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context;

public class WellSeenDbContext : DbContext
{
    public virtual DbSet<AdminDb> Admins { get; set; }
    public virtual DbSet<BookingDb> Bookings { get; set; }
    public virtual DbSet<BookingHistoryDb> BookingHistories { get; set; }
    public virtual DbSet<CinemaDb> Cinemas { get; set; }
    public virtual DbSet<HallDb> Halls { get; set; }
    public virtual DbSet<MovieDb> Movies { get; set; }
    public virtual DbSet<SeatDb> Seats { get; set; }
    public virtual DbSet<SessionDb> Sessions { get; set; }
    public virtual DbSet<SessionSeatDb> SessionSeats { get; set; }
    public virtual DbSet<TicketDb> Tickets { get; set; }
    public virtual DbSet<UserDb> Users { get; set; }

    public WellSeenDbContext(DbContextOptions<WellSeenDbContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AdminConfiguration());
        modelBuilder.ApplyConfiguration(new BookingConfiguration());
        modelBuilder.ApplyConfiguration(new BookingHistoryConfiguration());
        modelBuilder.ApplyConfiguration(new CinemaConfiguration());
        modelBuilder.ApplyConfiguration(new HallConfiguration());
        modelBuilder.ApplyConfiguration(new MovieConfiguration());
        modelBuilder.ApplyConfiguration(new SeatConfiguration());
        modelBuilder.ApplyConfiguration(new SessionConfiguration());
        modelBuilder.ApplyConfiguration(new SessionSeatConfiguration());
        modelBuilder.ApplyConfiguration(new TicketConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
    }
}
