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

    // Who placed the booking: the guest themselves, or a staff member booking on their behalf. Null for bookings made before this was tracked.
    public int? CreatedByUserId { get; set; }
    public Users? CreatedBy { get; set; }

    // Navigation Property: A booking has one payment
    public Payments Payment { get; set; }
}
