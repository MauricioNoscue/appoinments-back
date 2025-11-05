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
    public class TypeCitationService : BusinessBasic<TypeCitationListDto, TypeCitationCreateDto, TypeCitationEditDto, TypeCitation>, ITypeCitationService
    {
        private readonly ILogger<TypeCitationService> _logger;
        protected readonly IData<TypeCitation> Data;

        public TypeCitationService(IData<TypeCitation> data, IMapper mapper, ILogger<TypeCitationService> logger)
            : base(data, mapper)
        {
            Data = data;
            _logger = logger;
        }
    }

}
