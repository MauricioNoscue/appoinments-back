using Business.Interfaces.IBusinessImplements.appoinmentes;
using Entity.Domain.Enums;
using Entity.DTOs.Create;
using Entity.DTOs.Default.appoinments;
using Entity.DTOs.Select.appointments;
using Microsoft.AspNetCore.Mvc;
using Web.Controllers.ControllersBase.Web.Controllers.BaseController;

namespace ModelSecurity.Controllers.Implements.appoinments
{
    [Route("api/[controller]")]
    //[Authorize]
    [ApiController]
    [Produces("application/json")]
    public class DoctorController : BaseController<DoctorListDto, DoctorCreateDto, DoctorEditDto, IDoctorService>
    {
        public DoctorController(IDoctorService service, ILogger<DoctorController> logger) : base(service, logger)
        {
        }

        protected override Task AddAsync(DoctorCreateDto dto) => _service.CreateAsync(dto);
        protected override Task<bool> DeleteAsync(int id, DeleteType deleteType) => _service.DeleteAsync(id, deleteType);
        protected override Task<IEnumerable<DoctorListDto>> GetAllAsync(GetAllType getAllType) => _service.GetAllAsync(getAllType);
        protected override Task<DoctorListDto?> GetByIdAsync(int id) => _service.GetByIdAsync(id);
        protected override Task<bool> RestaureAsync(int id) => _service.RestoreLogical(id);
        protected override Task<bool> UpdateAsync(int id, DoctorEditDto dto) => _service.UpdateAsync(dto);
    }

}
