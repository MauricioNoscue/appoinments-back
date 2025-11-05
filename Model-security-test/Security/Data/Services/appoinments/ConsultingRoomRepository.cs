using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Interfaces.IDataImplement.Appoinments;
using Data.Repositoy;
using Entity.Domain.Models.Implements.appoinments;
using Entity.Infrastructure.Contexts;

namespace Data.Services.appoinments
{
    public class ConsultingRoomRepository : DataGeneric<ConsultingRoom>, IConsultoringRoomRepository
    {
        public ConsultingRoomRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
