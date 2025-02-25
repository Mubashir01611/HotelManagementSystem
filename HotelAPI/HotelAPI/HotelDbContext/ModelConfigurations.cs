using HotelAPI.Entities;
using HotelAPI.Enum;
using Microsoft.EntityFrameworkCore;
using System;
namespace HotelAPI.DBC
{
    public static class ModelConfigurations
    {
        public static void Configure(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Users>()
                .HasMany(x => x.Bookings)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Users>()
                .HasMany(x => x.Complaints)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Users>()
                .HasOne(x => x.Reviews)
                .WithOne(x => x.User)
                .HasForeignKey<Reviews>(x => x.ReviewID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rooms>()
                .HasMany(x => x.Bookings)
                .WithOne(x => x.Room)
                .HasForeignKey(x => x.RoomID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bookings>()
                .HasOne(x => x.Payment)
                .WithOne(x => x.Booking)
                .HasForeignKey<Payments>(x => x.PaymentID)
                .OnDelete(DeleteBehavior.Restrict);


            // Enum configurations
            modelBuilder.Entity<Payments>()
                .Property(p => p.Status)
                .HasConversion(
                    v => (int)v,
                    v => (PaymentStatus)System.Enum.ToObject(typeof(PaymentStatus), v)
                );

            modelBuilder.Entity<Bookings>()
                .Property(s => s.Status)
                .HasConversion(
                    v => (int)v,
                    v => (BookingStatus)System.Enum.ToObject(typeof(BookingStatus), v)
                );

            modelBuilder.Entity<Rooms>()
                .Property(r => r.Status)
                .HasConversion(
                    v => (int)v,
                    v => (RoomStatus)System.Enum.ToObject(typeof(RoomStatus), v)
                );

            modelBuilder.Entity<Rooms>()
                .Property(r => r.RoomType)
                .HasConversion(
                    v => (int)v,
                    v => (RoomType)System.Enum.ToObject(typeof(RoomType), v)
                );

            modelBuilder.Entity<Complaints>()
                .Property(s => s.Status)
                .HasConversion(
                    v => (int)v,
                    v => (ComplaintStatus)System.Enum.ToObject(typeof(ComplaintStatus), v)
                );

            modelBuilder.Entity<Payments>()
                .Property(p => p.PaymentMethod)
                .HasConversion(
                    v => (int)v,// Convert enum to string for storage/while saving
                   v => (PayMethod)System.Enum.ToObject(typeof(PayMethod), v) // Convert string back to enum while reading from database
                );
            modelBuilder.Entity<Employees>()
                .Property(e => e.Role)
                .HasConversion(
                    v => (int)v,// Convert enum to int for storage/while saving
                   v => (EmployeeRole)System.Enum.ToObject(typeof(EmployeeRole), v) // Convert int back to enum while reading from database
                );

            modelBuilder.Entity<Users>()
                    .Property(u => u.Role)
                    .HasConversion(
                        v => (int)v,// converts the enum to an integer when saving to the database
                        v => (UserRole)System.Enum.ToObject(typeof(UserRole), v)
                 );//converts the integer back to the enum when reading from the database.

        }
    }
}

