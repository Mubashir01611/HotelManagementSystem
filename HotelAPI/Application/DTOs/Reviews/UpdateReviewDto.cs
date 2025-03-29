namespace HotelAPI.DTOs.Reviews
{
    public class UpdateReviewDto
    {
        public int ID { get; set; }
        public int UserID { get; set; }
        public int RoomID { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
    }
}
