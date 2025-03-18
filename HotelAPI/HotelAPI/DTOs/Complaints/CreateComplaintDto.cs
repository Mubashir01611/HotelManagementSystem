using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.Complaints
{
    public class CreateComplaintDto
    {
        public int  ID { get; set; }

        [Required] 
        public int UserID { get; set; }  
        [Required] 
        public int BookingID { get; set; } 

        [Required]
        public string ComplaintText { get; set; }

        [Required]
        [EnumDataType(typeof(ComplaintStatus) )]
        public ComplaintStatus Status { get; set; } 
    }
}
