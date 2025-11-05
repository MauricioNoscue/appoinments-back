using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.Domain.Models.Base;

namespace Entity.DTOs.Select.appointments
{
    public class SheduleListDto : BaseModel
    {
        public string TypeCitationName { get; set; }
        public string NameDoctor { get; set; } = string.Empty;
        public string ConsultingRoomName { get; set; }
        public int NumberCitation { get; set; }

        public int RoomNumber { get; set; }
    }
}
