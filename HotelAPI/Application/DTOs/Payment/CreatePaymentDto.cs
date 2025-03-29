using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using HotelAPI.Enum;

namespace HotelAPI.DTOs.Payment
{
    public class CreatePaymentDto
    {
        public int ID { get; set; } 
        public int BookingID { get; set; }  
        public decimal AmountPaid { get; set; } 
        public PayMethod PaymentMethod { get; set; } // Cash, Credit Card, Online 
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending; // Pending, Completed, Failed
    }
}
