using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BolsaEmpleos_AcostaTorres.Modelo
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Cedula { get; set; }
        public string Nombres { get; set; }
        public string Correo { get; set; }
        public string Clave { get; set; }
        public string Rol { get; set; }
        public string DatoExtra { get; set; } // Matrícula (Estudiante/Graduado) o RUC (Empresa)
        public bool Activo { get; set; }
    }
}
