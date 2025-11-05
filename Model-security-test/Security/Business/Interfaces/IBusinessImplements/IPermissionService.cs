using Business.Interfaces.BusinessBasic;
using Entity.DTOs.Create.Security;
using Entity.DTOs.Default;
using Entity.DTOs.Select;

namespace Business.Interfaces.IBusinessImplements
{
    public interface IPermissionService : IBusiness<PermissionSelectDto, PermissionCreated,PermissionDto>
    {
    }
}
