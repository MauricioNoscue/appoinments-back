using Business.Interfaces.BusinessBasic;
using Entity.DTOs.Create.Security;
using Entity.DTOs.Default;
using Entity.DTOs.Select;

namespace Business.Interfaces.IBusinessImplements
{
    public interface IRolUserService : IBusiness<RolUserSelectDto,RolUserCreated,RolUserDto>
    {

        Task<IEnumerable<string>> GetAllRolUser(int idUser);
        Task<RolUserDto> AsignateUserRTo(int userId);
    }
}
