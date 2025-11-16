using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinariaApp.Modelos
{
    public class Mascota
    {
        public int IdMascota { get; set; }
        public int IdCliente { get; set; }
        public string NombreMascota { get; set; }
        public string Especie { get; set; }
        public int Edad { get; set; }

        // Campo adicional solo para mostrar el nombre del cliente en el grid
        public string NombreCliente { get; set; }
    }
}
