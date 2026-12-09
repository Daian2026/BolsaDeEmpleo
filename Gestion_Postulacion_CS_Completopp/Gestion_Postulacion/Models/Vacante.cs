namespace Gestion_Postulacion.Models
{
    public class Vacante
    {
        public int IdVacante { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Empresa { get; set; } = string.Empty;
        public bool Activa { get; set; }
        public DateTime FechaLimite { get; set; }

        public bool EstaVigente => Activa && DateTime.Today <= FechaLimite.Date;

        public override string ToString()
        {
            return $"{Titulo} - {Empresa}";
        }
    }
}
