namespace HotelAPI.DTOs.Reviews
{
    public class GetReviewDto
    {
        public int UserID { get; set; }
        public int RoomID { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
