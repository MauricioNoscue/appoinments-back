using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.Domain.Models.Base;

namespace Entity.Domain.Models.Implements.appoinments
{
    public class Citation : BaseModel
    {
        public int UserId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public TimeSpan? TimeBlock { get; set; }
        public string State { get; set; }
        public string Note { get; set; }
        public int ScheduleHourId { get; set; }

        public User User { get; set; }

        public ScheduleHour ScheduleHour { get; set; }
    }
}

