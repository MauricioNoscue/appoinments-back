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
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Business.Services.appoinements
{
    public class ScheduleService : BusinessBasic<SheduleListDto, SheduleCreateDto, SheduleEditDto, Shedule>, IScheduleService
    {
        private readonly ILogger<ScheduleService> _logger;
        protected readonly IData<Shedule> Data;

        public ScheduleService(IData<Shedule> data, IMapper mapper, ILogger<ScheduleService> logger)
            : base(data, mapper)
        {
            Data = data;
            _logger = logger;
        }
    }

}
