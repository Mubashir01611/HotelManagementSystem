using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;

namespace Persistence.Services
{
    public class SmtpClientService : IEmailService
    {
        Task IEmailService.SendBookingConfirmationAsync(int bookingId)
        {
            throw new NotImplementedException();
        }

        Task IEmailService.SendBookingReminderAsync(int bookingId)
        {
            throw new NotImplementedException();
        }

        Task<bool> IEmailService.SendEmailAsync(string to, string subject, string body, bool isHtml)
        {
            throw new NotImplementedException();
        }
    }
}
