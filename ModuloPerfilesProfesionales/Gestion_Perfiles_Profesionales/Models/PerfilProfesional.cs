using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Perfiles_Profesionales.Models
{
    public class PerfilProfesional
    {
        public int IdPerfil { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo {  get; set; }
        public string Telefono { get; set; }
        public string TipoPerfil { get; set; }
        public string ResumenProfesional { get; set; }
        public string Foto { get; set; }
        public string Habilidades { get; set; } 
        public string Empresa { get; set; } 
        public string Cargo { get; set; } 
    }
}
