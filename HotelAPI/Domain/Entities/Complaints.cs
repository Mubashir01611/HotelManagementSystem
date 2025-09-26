using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace HotelAPI.Entities
{
    public class Complaints
    {
        [Key]
        public int ComplaintID { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserID { get; set; }
        public Users User { get; set; }

        [Required]
        [ForeignKey("Booking")]
        public int BookingID { get; set; }
        public Bookings Booking { get; set; }

        [Required]
        public string ComplaintText { get; set; }

        [Required]
        public ComplaintStatus Status { get; set; } = ComplaintStatus.Inprocess;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
