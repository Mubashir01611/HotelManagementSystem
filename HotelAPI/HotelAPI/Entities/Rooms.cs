using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;
using Microsoft.EntityFrameworkCore;

public class Rooms
{

   [Key]
    public int RoomID { get; set; }

    [Required, MaxLength(10)]
    public string RoomNumber { get; set; }

    [Required, MaxLength(50)]
    public RoomType RoomType { get; set; } // Example: Single, Double, Suite

    [Required]
    public decimal PricePerNight { get; set; }

    [Required, MaxLength(20)]
    public RoomStatus Status { get; set; } = RoomStatus.Available; // Available, Booked, Under Maintenance
    public string RoomDetails { get; set; } 

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation Property: A room can have multiple bookings
    public ICollection<Bookings> Bookings { get; set; }
}
