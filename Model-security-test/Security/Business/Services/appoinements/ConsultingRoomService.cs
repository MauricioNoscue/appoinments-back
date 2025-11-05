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
    public class ConsultingRoomService : BusinessBasic<ConsultingRoomListDto, ConsultingRoomCreateDto, ConsultingRoomEditDto, ConsultingRoom>, IConsultingRoomService
    {
        private readonly ILogger<ConsultingRoomService> _logger;
        protected readonly IData<ConsultingRoom> Data;

        public ConsultingRoomService(IData<ConsultingRoom> data, IMapper mapper, ILogger<ConsultingRoomService> logger)
            : base(data, mapper)
        {
            Data = data;
            _logger = logger;
        }
    }

}
