using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTOs.Base;

namespace Entity.DTOs.Default.appoinments
{
    public class CitationEditDto :BaseDto
    {
       

        [Required(ErrorMessage = "El estado es obligatorio")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "El estado debe tener entre 3 y 20 caracteres")]
        public string State { get; set; }

        [StringLength(1000, ErrorMessage = "La nota no puede superar los 300 caracteres")]
        public string? Note { get; set; } = string.Empty;
    }
}
