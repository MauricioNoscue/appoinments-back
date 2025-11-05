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
    public class SheduleRepository : DataGeneric<Shedule>,ISheduleRepository
    {
        public SheduleRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
