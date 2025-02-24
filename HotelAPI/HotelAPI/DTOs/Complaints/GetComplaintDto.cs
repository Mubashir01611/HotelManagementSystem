using System.ComponentModel.DataAnnotations.Schema;

namespace HotelAPI.DTOs.Complaints
{
    public class GetComplaintDto
    { 
        public int UserID { get; set; }  
        public int? BookingID { get; set; } 
        public string ComplaintText { get; set; } 
        public string Status { get; set; } 

        public DateTime CreatedAt { get; set; }
    }
}
