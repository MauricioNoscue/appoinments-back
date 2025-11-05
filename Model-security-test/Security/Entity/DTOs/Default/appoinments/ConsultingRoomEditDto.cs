using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTOs.Base;

namespace Entity.DTOs.Default.appoinments
{
    public class ConsultingRoomEditDto : BaseDto
    {
        
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de sala es obligatorio")]
        [Range(1, 9999, ErrorMessage = "El número de sala debe estar entre 1 y 9999")]
        public int RoomNumber { get; set; }

        [Required(ErrorMessage = "El piso es obligatorio")]
        [Range(0, 100, ErrorMessage = "El piso debe estar entre 0 y 100")]
        public int Floor { get; set; }
        public string? Image { get; set; }
    }
}
