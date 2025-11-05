using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.Domain.Models.Base;

namespace Entity.Domain.Models.Implements.appoinments
{
    public class ConsultingRoom : BaseModel
    {
        public string Name { get; set; }
        public int RoomNumber { get; set; }
        public int Floor { get; set; }
        //public int BranchId { get; set; }
        public string? Image { get; set; }
        public bool? IsActive { get; set; }
        //public Branch Branch { get; set; }
        public List<Shedule> Shedules { get; set; }
    }
}
