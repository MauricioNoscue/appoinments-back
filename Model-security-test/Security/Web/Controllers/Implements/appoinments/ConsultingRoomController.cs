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
    public class ConsultingRoomController : BaseController<ConsultingRoomListDto, ConsultingRoomCreateDto, ConsultingRoomEditDto, IConsultingRoomService>
    {
        public ConsultingRoomController(IConsultingRoomService service, ILogger<ConsultingRoomController> logger) : base(service, logger)
        {
        }

        protected override Task AddAsync(ConsultingRoomCreateDto dto) => _service.CreateAsync(dto);
        protected override Task<bool> DeleteAsync(int id, DeleteType deleteType) => _service.DeleteAsync(id, deleteType);
        protected override Task<IEnumerable<ConsultingRoomListDto>> GetAllAsync(GetAllType getAllType) => _service.GetAllAsync(getAllType);
        protected override Task<ConsultingRoomListDto?> GetByIdAsync(int id) => _service.GetByIdAsync(id);
        protected override Task<bool> RestaureAsync(int id) => _service.RestoreLogical(id);
        protected override Task<bool> UpdateAsync(int id, ConsultingRoomEditDto dto) => _service.UpdateAsync(dto);
    }

}
