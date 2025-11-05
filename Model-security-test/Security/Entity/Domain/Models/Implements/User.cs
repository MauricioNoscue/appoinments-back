using Entity.Domain.Models.Base;
using Entity.Domain.Models.Implements.appoinments;

namespace Entity.Domain.Models.Implements
{
    public class User : BaseModel
    {
        public string? Password { get; set; } 
        public string Email { get; set; }

        public int PersonId { get; set; }

        public Person Person { get; set; }

        public List<Citation> Citation { get; set; }

        public ICollection<RolUser> RolUsers { get; set; } = [];
    }

}
