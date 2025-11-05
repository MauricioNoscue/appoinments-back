using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Business.Interfaces.BusinessBasic;
using Entity.DTOs.Create;
using Entity.DTOs.Default.appoinments;
using Entity.DTOs.Select.appointments;

namespace Business.Interfaces.IBusinessImplements.appoinmentes
{
    public interface IConsultingRoomService : IBusiness<ConsultingRoomListDto, ConsultingRoomCreateDto, ConsultingRoomEditDto>
    {
    }

}
