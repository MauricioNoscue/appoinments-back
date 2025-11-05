using Business.Interfaces.BusinessBasic;
using Entity.Domain.Models.Implements;
using Entity.DTOs.Create.Security;
using Entity.DTOs.Default;
using Entity.DTOs.Select;

namespace Business.Interfaces.IBusinessImplements
{
    public interface IFormModuleService : IBusiness<FormModuleSelectDto,FormModuleCreated,FormModuleDto>
    {
    }
}
