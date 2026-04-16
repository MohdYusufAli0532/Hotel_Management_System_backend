using HotelManagement.API.Controllers.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelManagement.API.Data
{

    public class AppDbContext : DbContext
    {
       
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

          
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Name)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(u => u.Email)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.HasIndex(u => u.Email)
                      .IsUnique(); 

                entity.Property(u => u.PasswordHash)
                      .IsRequired();

                entity.Property(u => u.Phone)
                      .HasMaxLength(15);

                entity.Property(u => u.Role)
                      .IsRequired()
                      .HasMaxLength(20);
            });

           
            modelBuilder.Entity<Hotel>(entity =>
            {
                entity.HasKey(h => h.Id);

                entity.Property(h => h.Name)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(h => h.Location)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(h => h.Description)
                      .HasMaxLength(500);
            });

      
            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasKey(r => r.Id);

                entity.Property(r => r.RoomNumber)
                      .IsRequired()
                      .HasMaxLength(20);

                entity.Property(r => r.RoomType)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(r => r.PricePerNight)
                      .HasColumnType("decimal(18,2)");

                entity.Property(r => r.IsAvailable)
                      .HasDefaultValue(true); // Default available

                // One Hotel -> Many Rooms
                entity.HasOne(r => r.Hotel)
                      .WithMany(h => h.Rooms)
                      .HasForeignKey(r => r.HotelId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

          
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(b => b.Id);

                entity.Property(b => b.CheckInDate)
                      .IsRequired();

                entity.Property(b => b.CheckOutDate)
                      .IsRequired();

                entity.Property(b => b.TotalAmount)
                      .HasColumnType("decimal(18,2)");

                entity.Property(b => b.BookingStatus)
                      .IsRequired()
                      .HasMaxLength(30);

                // One User -> Many Bookings
                entity.HasOne(b => b.User)
                      .WithMany(u => u.Bookings)
                      .HasForeignKey(b => b.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // One Room -> Many Bookings
                entity.HasOne(b => b.Room)
                      .WithMany(r => r.Bookings)
                      .HasForeignKey(b => b.RoomId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

 
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Amount)
                      .HasColumnType("decimal(18,2)");

                entity.Property(p => p.PaymentStatus)
                      .IsRequired()
                      .HasMaxLength(30);

                entity.Property(p => p.TransactionId)
                      .HasMaxLength(100);

                // One Booking -> One Payment
                entity.HasOne(p => p.Booking)
                      .WithOne(b => b.Payment)
                      .HasForeignKey<Payment>(p => p.BookingId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
