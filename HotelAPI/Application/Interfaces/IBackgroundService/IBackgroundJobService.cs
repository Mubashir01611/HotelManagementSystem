using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IBackgroundService
{
    public interface IBackgroundJobService
    {
        void EnqueueBookingConfirmationEmail(int bookingId);
      //  void ScheduleBookingReminderEmail(int bookingId, DateTime scheduleAt);
    }
}
