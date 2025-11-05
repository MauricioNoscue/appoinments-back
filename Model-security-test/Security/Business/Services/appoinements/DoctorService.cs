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
    public class DoctorService : BusinessBasic<DoctorListDto, DoctorCreateDto, DoctorEditDto, Doctor>, IDoctorService
    {
        private readonly ILogger<DoctorService> _logger;
        protected readonly IData<Doctor> Data;

        public DoctorService(IData<Doctor> data, IMapper mapper, ILogger<DoctorService> logger)
            : base(data, mapper)
        {
            Data = data;
            _logger = logger;
        }
    }

}
