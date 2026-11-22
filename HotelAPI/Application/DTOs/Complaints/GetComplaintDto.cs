using System.ComponentModel.DataAnnotations.Schema;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.Complaints
{
    public class GetComplaintDto
    { 
        public int ComplaintID { get; set; }
        public int UserID { get; set; }
        public int? BookingID { get; set; } 
        public string ComplaintText { get; set; } 
        public ComplaintStatus Status { get; set; } 

        public DateTime CreatedAt { get; set; }
    }
}
