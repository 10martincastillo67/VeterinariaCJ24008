using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinariaApp.Modelos
{
    public class Cita
    {
        public int IdCita { get; set; }
        public int IdMascota { get; set; }
        public DateTime FechaCita { get; set; }
        public TimeSpan HoraCita { get; set; }
        public string Motivo { get; set; }
        public string Estado { get; set; }

        // Campo adicional para mostrar el nombre de la mascota en la vista
        public string NombreMascota { get; set; }
    }
}
