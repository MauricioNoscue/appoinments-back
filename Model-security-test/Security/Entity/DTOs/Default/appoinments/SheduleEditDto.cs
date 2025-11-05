using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity.DTOs.Base;

namespace Entity.DTOs.Default.appoinments
{
    public class SheduleEditDto : BaseDto
    {
    

        [Required(ErrorMessage = "El tipo de cita es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un tipo de cita válido")]
        public int TypeCitationId { get; set; }

        [Required(ErrorMessage = "El doctor es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un doctor válido")]
        public int DoctorId { get; set; }

        [Required(ErrorMessage = "El consultorio es obligatorio")]
        [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar un consultorio válido")]
        public int ConsultingRoomId { get; set; }

        [Required(ErrorMessage = "El número de citas es obligatorio")]
        [Range(1, 500, ErrorMessage = "El número de citas debe estar entre 1 y 500")]
        public int NumberCitation { get; set; }


    }
}
