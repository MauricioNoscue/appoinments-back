using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Business.Interfaces.IBusinessImplements.appoinmentes;
using Business.Repository;
using Data.Interfaces.DataBasic;
using Entity.Domain.Models.Implements;
using Entity.Domain.Models.Implements.appoinments;
using Entity.DTOs.Create;
using Entity.DTOs.Default.appoinments;
using Entity.DTOs.Select.appointments;
using Microsoft.Extensions.Logging;

namespace Business.Services.appoinements
{
    public class CitationService : BusinessBasic<CitationListDto, CitationCreateDto,CitationEditDto,Citation>, ICitationService
    {
        private readonly ILogger<CitationService> _logger;
        protected readonly IData<Citation> Data;
        public CitationService(IData<Citation> data, IMapper mapper, ILogger<CitationService> logger) : base(data, mapper)
        {
            Data = data;
            _logger = logger;
        }
    }
}
