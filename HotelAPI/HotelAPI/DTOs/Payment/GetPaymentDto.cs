using HotelAPI.Enum;
using System.ComponentModel.DataAnnotations;

namespace HotelAPI.DTOs.Payment
{
    public class GetPaymentDto
    {
        public int BookingID { get; set; }

        public DateTime PaymentDate { get; set; } 

        public decimal AmountPaid { get; set; }

        public PayMethod PaymentMethod { get; set; } // Cash, Credit Card, Online
        public PaymentStatus Status { get; set; }
    }
}
