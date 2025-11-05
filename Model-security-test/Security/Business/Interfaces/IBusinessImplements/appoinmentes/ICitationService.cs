using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Business.Interfaces.BusinessBasic;
using Entity.DTOs.Create;
using Entity.DTOs.Create.Security;
using Entity.DTOs.Default;
using Entity.DTOs.Default.appoinments;
using Entity.DTOs.Select;
using Entity.DTOs.Select.appointments;

namespace Business.Interfaces.IBusinessImplements.appoinmentes
{
    public interface ICitationService : IBusiness<CitationListDto, CitationCreateDto, CitationEditDto>
    {
    }
}
