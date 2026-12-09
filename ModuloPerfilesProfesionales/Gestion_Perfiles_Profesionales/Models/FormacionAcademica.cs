using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Perfiles_Profesionales.Models
{
    public class FormacionAcademica
    {
        public string Institucion { get; set; } = "";
        public string Facultad { get; set; } = "";
        public string Carrera { get; set; } = "";
        public string Nivel { get; set; } = "";

        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public bool EnCurso { get; set; }
    
    }
}
