using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Business.Interfaces.IBusinessImplements.appoinmentes;
using Business.Repository;
using Data.Interfaces.DataBasic;
using Entity.Domain.Models.Implements.appoinments;
using Entity.DTOs.Create;
using Entity.DTOs.Default.appoinments;
using Entity.DTOs.Select.appointments;
using Microsoft.Extensions.Logging;

namespace Business.Services.appoinements
{
    public class ScheduleHourService : BusinessBasic<ScheduleHourListDto, ScheduleHourCreateDto, ScheduleHourEditDto, ScheduleHour>, IScheduleHourService
    {
        private readonly ILogger<ScheduleHourService> _logger;
        protected readonly IData<ScheduleHour> Data;

        public ScheduleHourService(IData<ScheduleHour> data, IMapper mapper, ILogger<ScheduleHourService> logger)
            : base(data, mapper)
        {
            Data = data;
            _logger = logger;
        }
    }

}
