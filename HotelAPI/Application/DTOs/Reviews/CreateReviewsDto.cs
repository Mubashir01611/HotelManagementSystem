using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace HotelAPI.DTOs.Reviews
{
    public class CreateReviewsDto
    {
        public int ID { get; set; }

        [Required, ForeignKey("User")]
        public int UserID { get; set; } 

        [Required, ForeignKey("Room")]
        public int RoomID { get; set; } 

        [Required, Range(1, 5)]
        public int Rating { get; set; } // 1 to 5 stars

        [MaxLength(500)]
        public string Comment { get; set; }
    }
}
