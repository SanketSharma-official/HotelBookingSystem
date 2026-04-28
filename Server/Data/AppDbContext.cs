using Microsoft.EntityFrameworkCore;
using HotelBookingSystem.Models;
namespace HotelBookingSystem.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Room> Rooms{get; set;}
    public DbSet<Booking> Bookings{get; set;}
    public DbSet<User> Users{get; set;}
    public DbSet<Payment> Payments{get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<User>()
        .HasMany(u => u.Bookings)
        .WithOne(b => b.User)
        .HasForeignKey(b => b.UserId)
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Room>()
        .HasMany(r => r.Bookings)
        .WithOne(b => b.Room)
        .HasForeignKey(b => b.RoomId)
        .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<Booking>()
        .HasOne(b => b.Payment)
        .WithOne(p => p.Booking)
        .HasForeignKey<Payment>(p => p.BookingId)
        .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<User>()
        .HasIndex(u => u.Email)
        .IsUnique();

    modelBuilder.Entity<Room>()
        .HasIndex(r => r.RoomNumber)
        .IsUnique();
}
}