using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.DTOs.Create.Security
{
    internal class UserCreate
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string? Password { get; set; }
        public int? PersonId { get; set; }

    }
}
