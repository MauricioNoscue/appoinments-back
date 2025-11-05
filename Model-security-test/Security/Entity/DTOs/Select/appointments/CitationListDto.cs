using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.Domain.Models.Base;

namespace Entity.DTOs.Select.appointments
{
    public class CitationListDto : BaseModel
    {
        public int UserId { get; set; }
        public string State { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public DateTime AppointmentDate { get; set; }
        public TimeSpan? TimeBlock { get; set; }
        public int ScheduleHourId { get; set; }
        public string NameDoctor { get; set; }
        public string ConsultingRoomName { get; set; }
        public int RoomNumber { get; set; }
        public string PatientName { get; set; } = string.Empty;



    }
}
