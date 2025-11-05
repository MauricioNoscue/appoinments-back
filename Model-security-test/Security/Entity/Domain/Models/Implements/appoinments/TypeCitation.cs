using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.Domain.Models.Base;

namespace Entity.Domain.Models.Implements.appoinments
{
    public class TypeCitation : BaseModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }

        public List<Shedule> Shedules { get; set; }
    }
}
