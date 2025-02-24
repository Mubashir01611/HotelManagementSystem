using System.ComponentModel.DataAnnotations.Schema;

namespace HotelAPI.DTOs.Complaints
{
    public class UpdateComplaintDto
    {
        public int ComplaintID { get; set; } 
        public int UserID { get; set; }
        public Users User { get; set; } 
        public int? BookingID { get; set; } 
        public string ComplaintText { get; set; } 
        public string Status { get; set; }  
    }
}
