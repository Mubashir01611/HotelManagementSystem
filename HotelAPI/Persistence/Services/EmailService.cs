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

        public async Task SendBookingConfirmationAsync(int bookingId)
        {
          try
            {
                using var scope = _serviceProvider.CreateScope();
                var _dataContext = scope.ServiceProvider.GetRequiredService<DataContext>();
            //    var backgroundJobService = scope.ServiceProvider.GetRequiredService<IBackgroundJobService>();

                var booking = await _dataContext.Bookings
                .Include(b => b.User)
                .Include(b => b.Room)
                .FirstOrDefaultAsync(b => b.BookingID == bookingId);

                if(booking != null && booking.User != null && booking.Room != null )
                {
                    var subject = $"Booking Confirmed - MyHotel";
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

        public async Task<bool> SendEmailAsync(string to, string subject, string body, bool isHtml = true)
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
            var bookingReference = $"BK{booking.BookingUid:D6}"; // Generate reference like BK000001

            return $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <style>
                        body {{ 
                            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; 
                            line-height: 1.6; 
                            color: #333; 
                            margin: 0;
                            padding: 0;
                            background-color: #f4f4f4;
                        }}
                        .container {{ 
                            max-width: 600px; 
                            margin: 0 auto; 
                            background-color: white;
                            box-shadow: 0 0 20px rgba(0,0,0,0.1);
                        }}
                        .header {{ 
                            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
                            color: white; 
                            padding: 40px 20px; 
                            text-align: center; 
                        }}
                        .header h1 {{ margin: 0; font-size: 28px; }}
                        .header h2 {{ margin: 10px 0 0 0; font-weight: 300; }}
                        .content {{ padding: 40px 30px; }}
                        .booking-card {{ 
                            background: linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%);
                            padding: 25px; 
                            margin: 25px 0; 
                            border-radius: 10px;
                            border-left: 5px solid #667eea;
                        }}
                        .booking-detail {{ 
                            display: flex; 
                            justify-content: space-between; 
                            margin: 12px 0;
                            padding: 8px 0;
                            border-bottom: 1px solid #eee;
                        }}
                        .booking-detail:last-child {{ border-bottom: none; }}
                        .label {{ font-weight: 600; color: #555; }}
                        .value {{ font-weight: 500; color: #333; }}
                        .highlight {{ 
                            color: #667eea; 
                            font-weight: bold; 
                            font-size: 18px;
                        }}
                        .footer {{ 
                            background-color: #f8f9fa;
                            text-align: center; 
                            padding: 30px 20px; 
                            color: #666; 
                            font-size: 14px; 
                        }}
                        .contact-info {{ 
                            background-color: #e9ecef;
                            padding: 20px;
                            margin: 20px 0;
                            border-radius: 8px;
                        }}
                    </style>
                </head>
                <body>
                    <div class='container'>
                        <div class='header'>
                            <h1>🏨 MyHotel</h1>
                            <h2>Booking Confirmation</h2>
                        </div>
                        
                        <div class='content'>
                            <p style='font-size: 18px; margin-bottom: 10px;'>Dear {booking.User.FullName},</p>
                            <p>Thank you for choosing MyHotel! We're excited to welcome you. Your booking has been confirmed.</p>
                            
                            <div class='booking-card'>
                                <h3 style='margin-top: 0; color: #667eea;'>📋 Booking Details</h3>
                                
                                <div class='booking-detail'>
                                    <span class='label'>Booking Reference:</span>
                                    <span class='value highlight'>{bookingReference}</span>
                                </div>
                                
                                <div class='booking-detail'>
                                    <span class='label'>Room Number:</span>
                                    <span class='value'>{booking.Room?.RoomNumber ?? "TBA"}</span>
                                </div>
                                
                            
                                
                                <div class='booking-detail'>
                                    <span class='label'>Check-in:</span>
                                    <span class='value'>{booking.CheckInDate:dddd, MMMM dd, yyyy}</span>
                                </div>
                                
                                <div class='booking-detail'>
                                    <span class='label'>Check-out:</span>
                                    <span class='value'>{booking.CheckOutDate:dddd, MMMM dd, yyyy}</span>
                                </div>
                                
                                <div class='booking-detail'>
                                    <span class='label'>Total Amount:</span>
                                    <span class='value highlight'>${booking.TotalAmount:F2}</span>
                                </div>
                                
                                <div class='booking-detail'>
                                    <span class='label'>Status:</span>
                                    <span class='value' style='color: #28a745;'>✅ {booking.Status}</span>
                                </div>
                            </div>
                            
                            <div class='contact-info'>
                                <h4 style='margin-top: 0;'>📞 Need Assistance?</h4>
                                <p style='margin: 5px 0;'>Email: <strong>support@myhotel.com</strong></p>
                                <p style='margin: 5px 0;'>Phone: <strong>+1-555-HOTEL (46835)</strong></p>
                                <p style='margin: 5px 0;'>Available 24/7 for your convenience</p>
                            </div>
                            
                            <p><strong>Important Notes:</strong></p>
                            <ul style='padding-left: 20px;'>
                                <li>Check-in time: 3:00 PM | Check-out time: 11:00 AM</li>
                                <li>Please bring a valid ID and credit card at check-in</li>
                                <li>Free Wi-Fi and parking included</li>
                                <li>Cancellation allowed up to 24 hours before check-in</li>
                            </ul>
                            
                            <p>We look forward to providing you with an exceptional stay experience!</p>
                            
                            <p style='margin-top: 30px;'>
                                Best regards,<br>
                                <strong>The MyHotel Team</strong>
                            </p>
                        </div>
                        
                        <div class='footer'>
                            <p style='margin: 0;'>&copy; 2024 MyHotel. All rights reserved.</p>
                            <p style='margin: 5px 0 0 0;'>123 Hotel Street, City, State 12345</p>
                            <p style='margin: 5px 0 0 0;'>🌐 www.myhotel.com</p>
                        </div>
                    </div>
                </body>
                </html>";
        }
        #endregion
    }
}
