using HotelAPI.Enum;
using System.ComponentModel.DataAnnotations;

namespace HotelAPI.DTOs.Payment
{
    public class DetailPaymentDto
    {

        public int ID { get; set; } 
        public int BookingID { get; set; } 

        public DateTime PaymentDate { get; set; }  
        public decimal AmountPaid { get; set; } 
        public PayMethod PaymentMethod { get; set; } // Cash, Credit Card, Online 
        public PaymentStatus Status { get; set; }
    }
}
