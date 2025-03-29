using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HotelAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Interfaces
{
    public interface IDataContext
    {

          DbSet<Users> Users { get; set; }
          DbSet<Bookings> Bookings { get; set; }
          DbSet<Rooms> Rooms { get; set; }
          DbSet<Payments> Payments { get; set; }
          DbSet<Complaints> Complaints { get; set; }
          DbSet<Reviews> Reviews { get; set; }
          DbSet<Employees> Employees { get; set; }
         void OnConfiguring(DbContextOptionsBuilder optionsBuilder);
        void OnModelCreating(ModelBuilder modelBuilder);
    }
}
