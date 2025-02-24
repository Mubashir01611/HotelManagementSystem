using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

public class Payments
{
    [Key]
    public int PaymentID { get; set; }

    [Required, ForeignKey("Booking")]
    public int BookingID { get; set; }
    public Bookings Booking { get; set; }

    public DateTime PaymentDate { get; set; } = DateTime.Now;

    [Required]
    public decimal AmountPaid { get; set; }

    [Required, MaxLength(50)]
    public PayMethod PaymentMethod { get; set; } // Cash, Credit Card, Online

    [Required, MaxLength(20)]
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending; // Pending, Completed, Failed
}
