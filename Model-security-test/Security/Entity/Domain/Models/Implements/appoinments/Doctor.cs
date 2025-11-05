using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.Domain.Models.Base;

namespace Entity.Domain.Models.Implements.appoinments
{
    public class Doctor : BaseModel
    {
        public int SpecialtyId { get; set; }
        public Specialty Specialty { get; set; }
        public bool Active { get; set; }
        public string? EmailDoctor { get; set; }
        public string Image { get; set; } = string.Empty;
        public int PersonId { get; set; }
        public Person Person { get; set; }
        public List<Shedule> Shedules { get; set; }
    }
}
