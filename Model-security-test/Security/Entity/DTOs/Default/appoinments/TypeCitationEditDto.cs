using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTOs.Base;

namespace Entity.DTOs.Default.appoinments
{
    public class TypeCitationEditDto : BaseDto
    {
  

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres")]
        public string Name { get; set; }

        [StringLength(50, MinimumLength = 5, ErrorMessage = "La descripción debe tener entre 5 y 50 caracteres")]
        public string? Description { get; set; } = string.Empty; // opcional, pero validada si llega

        [StringLength(50, ErrorMessage = "El icono no puede superar los 50 caracteres")]
        public string? Icon { get; set; } = string.Empty;
    }
}
