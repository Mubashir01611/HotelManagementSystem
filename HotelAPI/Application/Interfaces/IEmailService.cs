using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IEmailService
    {
        Task SendBookingConfirmationAsync(Guid bookingId);
     //   Task SendBookingReminderAsync(int bookingId);
        Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = true);
    }
}
