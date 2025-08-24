using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Interfaces;
using Application.Interfaces.IBackgroundService;
using Hangfire;
using Microsoft.Extensions.Logging;

namespace Persistence.Services
{
    public class BackgroundJobService : IBackgroundJobService
    {
        private readonly IEmailService _emailService;
        private readonly ILogger<BackgroundJobService> _logger;

        public BackgroundJobService(IEmailService emailService, ILogger<BackgroundJobService> logger)
        {
            _emailService = emailService;
             _logger = logger;
        }

        public void EnqueueBookingConfirmationEmail(Guid bookingId)
        {
            var jobId = BackgroundJob.Enqueue(() => ProcessBookingConfirmationWithRetry(bookingId));
            _logger.LogInformation($"Enqueued booking confirmation email for booking {bookingId} with job ID {jobId}");
        }


        #region Function

        [AutomaticRetry(Attempts = 3, DelaysInSeconds = new int[] { 60, 300, 900 })]
        public async Task ProcessBookingConfirmationWithRetry(Guid bookingId)
        {
            try
            {
                await _emailService.SendBookingConfirmationAsync(bookingId);
                _logger.LogInformation($"Successfully processed confirmation email for booking {bookingId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to process confirmation email for booking {bookingId}");
                throw; // Re-throw to trigger Hangfire retry
            }
        }
        #endregion
    }
}
