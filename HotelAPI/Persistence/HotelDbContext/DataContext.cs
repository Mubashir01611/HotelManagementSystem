
using Application.Interfaces;
using HotelAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace HotelAPI.DBC
{
    public class DataContext : DbContext, IDataContext
    {
        public DataContext()
        {
        }
        public DataContext(DbContextOptions options) : base(options)
        {
        }

        public virtual DbSet<Users> Users { get; set; }
        public virtual DbSet<Bookings> Bookings { get; set; }
        public virtual DbSet<Rooms> Rooms { get; set; }
        public virtual DbSet<Payments> Payments { get; set; }
        public virtual DbSet<Complaints> Complaints { get; set; }
        public virtual DbSet<Reviews> Reviews { get; set; }
        public virtual DbSet<Employees> Employees { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer("Server=DESKTOP-9IAFJEN\\MSSQLSERVER01; Database=FYP; Trusted_Connection=True;TrustServerCertificate=Yes;");
        //    }
        //}
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);
          
        //    modelBuilder.Configure();
        //}

       protected  override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=DESKTOP-9IAFJEN\\MSSQLSERVER01; Database=FYP; Trusted_Connection=True;TrustServerCertificate=Yes;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

               modelBuilder.Configure();        }
        }
    }
