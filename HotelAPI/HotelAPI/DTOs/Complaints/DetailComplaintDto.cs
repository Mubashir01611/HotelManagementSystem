namespace HotelAPI.DTOs.Complaints
{
    public class DetailComplaintDto
    {
        public int ComplaintID { get; set; }
        public int UserID { get; set; }
        public int? BookingID { get; set; }
        public string ComplaintText { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
