using System;
using System.Net;
using System.Net.Mail;
using Application.Interfaces;
using Application.Interfaces.IBackgroundService;
using HotelAPI.DBC;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Persistence.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;
        private readonly IServiceProvider _serviceProvider;

        public EmailService(IConfiguration configuration,ILogger<EmailService> logger,IServiceProvider serviceProvider)
        {
            _configuration = configuration;
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public async Task SendBookingConfirmationAsync(Guid bookingId)
        {
          try
            {
                using var scope = _serviceProvider.CreateScope();
                var _dataContext = scope.ServiceProvider.GetRequiredService<DataContext>();
            //    var backgroundJobService = scope.ServiceProvider.GetRequiredService<IBackgroundJobService>();

                var booking = await _dataContext.Bookings
                .Include(b => b.User)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.BookingUid == bookingId);

                if(booking != null && booking.User != null && booking.Room != null )
                {
                    var subject = $"Booking Confirmed - MyHotel";
                 //   var body2 = $"Thank you for choosing us - MyHotel. This email confirms your stay with us Mr{}";
                    var body = GenerateBookingConfirmationEmail(booking);
                    var emailSent = await SendEmailAsync(booking.User.FullName,subject,body);
                    if (emailSent)
                    {
                        _logger.LogInformation($"Booking confirmation email sent successfully for booking ID {bookingId}");
                    }
                    else
                    {
                        _logger.LogWarning($"Failed to send booking confirmation email for booking ID {bookingId}");
                    }
                }
                else
                {
                    _logger.LogWarning($"Booking with ID {bookingId} not found or missing user/room details.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error from EmailService while sending booking confirmation for booking ID {bookingId}");
                throw;
            }

        }

        public async Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = false)
        {
            try
            {
                var smtpSettings = _configuration.GetSection("EmailSettings");
                var smtpServer = smtpSettings["SmtpServer"];
                if (!int.TryParse(smtpSettings["SmtpPort"], out var smtpPort))
                    throw new InvalidOperationException("SMTP port is not configured correctly (null or not an integer).");
                var smtpUsername = smtpSettings["SmtpUsername"];
                var smtpPassword = smtpSettings ["SmtpPassword"];
                var fromEmail = smtpSettings["FromEmail"];
                var displayName = smtpSettings["DisplayName"];

                var client = new SmtpClient(smtpServer, smtpPort)
                {
                    Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                    EnableSsl = true,
                    Timeout = 30000
                };
                // Fix for CS8602: Ensure fromEmail and displayName are not null before using them
                var fromEmailValue = fromEmail?.Trim();
                var displayNameValue = displayName ?? string.Empty;
                if (string.IsNullOrWhiteSpace(fromEmailValue))
                    throw new InvalidOperationException("FromEmail is not configured in EmailSettings.");

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmailValue),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml,
                    Priority = MailPriority.Normal
                };

                Console.WriteLine(mailMessage);
            

              //  mailMessage.ReplyToList.Add(to);
                mailMessage.To.Add("buisness21112@gmail.com");
                await client.SendMailAsync(mailMessage);    
               _logger.LogInformation($"Email sent successfully to {to} with subject '{subject}'");
                return true;
            }
            catch (Exception ex)
          
            {
                _logger.LogError(ex, $"Error sending email to {to} with subject '{subject}'");
                return false;
            }
        }



        #region EmailRegion
        private string GenerateBookingConfirmationEmail(Bookings booking)
        {
            return $@"
                   
                            🏨 MyHotel
                           Booking Confirmation
                       Dear {booking.User.FullName}
            Thank you for choosing MyHotel! We're excited to welcome you. Your booking has been confirmed
                            
                        
                                    Room Number:
                                  {booking.Room?.RoomNumber ?? "TBA"}";
        }
        #endregion
    }
}
