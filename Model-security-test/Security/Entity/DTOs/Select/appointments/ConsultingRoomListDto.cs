using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.Domain.Models.Base;

namespace Entity.DTOs.Select.appointments
{
    public class ConsultingRoomListDto : BaseModel
    {
        public string Name { get; set; } = string.Empty;
        public int RoomNumber { get; set; }
        public int Floor { get; set; }
        public string? Image { get; set; }
    }
}
