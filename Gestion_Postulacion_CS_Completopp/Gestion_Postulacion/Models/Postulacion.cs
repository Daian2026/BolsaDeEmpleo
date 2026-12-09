namespace Gestion_Postulacion.Models
{
    public class Postulacion
    {
        public int IdPostulacion { get; set; }
        public int IdVacante { get; set; }
        public string TituloVacante { get; set; } = string.Empty;
        public string Empresa { get; set; } = string.Empty;
        public string Identificacion { get; set; } = string.Empty;
        public string NombresPostulante { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string TipoPerfil { get; set; } = string.Empty;
        public string NombreCurriculum { get; set; } = string.Empty;
        public string RutaCurriculum { get; set; } = string.Empty;
        public DateTime FechaPostulacion { get; set; }
        public string Estado { get; set; } = "Recibida";
        public string ObservacionEmpresa { get; set; } = string.Empty;
    }
}
