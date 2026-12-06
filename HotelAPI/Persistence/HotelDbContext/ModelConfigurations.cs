
using HotelAPI.Entities;
using HotelAPI.Enum;
using Microsoft.EntityFrameworkCore; 
namespace HotelAPI.DBC
{
    public static class ModelConfigurations
    {
        public static void Configure(this ModelBuilder modelBuilder)
        {
            // Hides soft-deleted users from every query. Queries that read booking/complaint history
            // with the guest included must call IgnoreQueryFilters(), or those rows disappear too.
            modelBuilder.Entity<Users>().HasQueryFilter(u => !u.IsDeleted);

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
                .HasMany(x => x.Bookings) //room can't have many bookings
                .WithOne(x => x.Room)
                .HasForeignKey(x => x.RoomID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bookings>()
                .HasOne(b => b.CreatedBy)
                .WithMany()
                .HasForeignKey(b => b.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Bookings>()
                .HasOne(b => b.Payment)
                .WithOne(p => p.Booking)
                .HasForeignKey<Payments>(p => p.BookingID)
               .OnDelete(DeleteBehavior.Cascade);

            // Enum configurations

            //Payment
            modelBuilder.Entity<Payments>()
                .Property(p => p.Status)
                .HasConversion(
                    v => (int)v,
                    v => (PaymentStatus)System.Enum.ToObject(typeof(PaymentStatus), v)
                );
            //PaymentMethod
            modelBuilder.Entity<Payments>()
                .Property(p => p.PaymentMethod)
                .HasConversion(
                    v => (int)v,// Convert enum to string for storage/while saving
                   v => (PayMethod)System.Enum.ToObject(typeof(PayMethod), v) // Convert string back to enum while reading from database
                );
            //Booking
            modelBuilder.Entity<Bookings>()
                .Property(s => s.Status)
                .HasConversion(
                    v => (int)v,
                    v => (BookingStatus)System.Enum.ToObject(typeof(BookingStatus), v)
                );

            //RoomsStatus
            modelBuilder.Entity<Rooms>()
                .Property(r => r.Status)
                .HasConversion(
                    v => (int)v,
                    v => (RoomStatus)System.Enum.ToObject(typeof(RoomStatus), v)
                );

            //RoomType
            modelBuilder.Entity<Rooms>()
                .Property(r => r.RoomType)
                .HasConversion(
                    v => (int)v,
                    v => (RoomType)System.Enum.ToObject(typeof(RoomType), v)
                );

            //ComplaintStatus
            modelBuilder.Entity<Complaints>()
                .Property(s => s.Status)
                .HasConversion(
                    v => (int)v,
                    v => (ComplaintStatus)System.Enum.ToObject(typeof(ComplaintStatus), v)
                );

          //EmployeeRole
            modelBuilder.Entity<Employees>()
                .Property(e => e.Role)
                .HasConversion(
                    v => (int)v,// Convert enum to int for storage/while saving
                   v => (EmployeeRole)System.Enum.ToObject(typeof(EmployeeRole), v) // Convert int back to enum while reading from database
                );

            //UserRole
            modelBuilder.Entity<Users>()
                    .Property(u => u.Role)
                    .HasConversion(
                        userRole => (int)userRole,// converts the enum to an integer when saving to the database
                        userRole => (UserRole)System.Enum.ToObject(typeof(UserRole), userRole)
                 );//converts the integer back to the enum when reading from the database.

        }
    }
}

