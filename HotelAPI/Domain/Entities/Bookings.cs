using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

public class Bookings
{
    [Key]
    public int BookingID { get; set; }
    public Guid BookingUid { get; set; } = Guid.NewGuid();


    [Required, ForeignKey("User")]
    public int UserID { get; set; }
    public Users User { get; set; }



    [Required, ForeignKey("Room")]
    public int RoomID { get; set; }
    public Rooms Room { get; set; }



    [Required]
    public DateTime CheckInDate { get; set; }

    [Required]
    public DateTime CheckOutDate { get; set; }

    [Required ]
    public BookingStatus Status { get; set; } = BookingStatus.Pending; // Pending, Checked In, Checked Out, Cancelled

    public decimal? TotalAmount { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation Property: A booking has one payment
    public Payments Payment { get; set; }
}
