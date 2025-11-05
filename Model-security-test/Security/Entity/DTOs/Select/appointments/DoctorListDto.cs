using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.Domain.Models.Base;

namespace Entity.DTOs.Select.appointments
{
    public class DoctorListDto : BaseModel
    {
        public string SpecialtyName { get; set; } = string.Empty;
        public bool Active { get; set; }
        public string Image { get; set; } = string.Empty;
        public string? FullName { get; set; }
        public string EmailDoctor { get; set; } = string.Empty;
        public int PersonId { get; set; }

    }
}
