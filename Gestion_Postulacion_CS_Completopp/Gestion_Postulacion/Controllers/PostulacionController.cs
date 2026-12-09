using System.Net.Mail;
using Gestion_Postulacion.Models;

namespace Gestion_Postulacion.Controllers
{
    public class PostulacionController
    {
        private readonly List<Vacante> _vacantes = new();
        private readonly List<Postulacion> _postulaciones = new();
        private int _secuenciaId = 1;

        public PostulacionController()
        {
            CargarVacantesDemo();
            CargarPostulacionesDemo();
        }

        private void CargarVacantesDemo()
        {
            _vacantes.Add(new Vacante
            {
                IdVacante = 101,
                Titulo = "Desarrollador Junior .NET",
                Empresa = "TechSolutions S.A.",
                Activa = true,
                FechaLimite = DateTime.Today.AddDays(12)
            });
            _vacantes.Add(new Vacante
            {
                IdVacante = 102,
                Titulo = "Analista de Soporte TI",
                Empresa = "Grupo Corporativo Pacífico",
                Activa = true,
                FechaLimite = DateTime.Today.AddDays(8)
            });
            _vacantes.Add(new Vacante
            {
                IdVacante = 103,
                Titulo = "Asistente de Base de Datos SQL",
                Empresa = "DataCore Ecuador",
                Activa = true,
                FechaLimite = DateTime.Today.AddDays(5)
            });
            _vacantes.Add(new Vacante
            {
                IdVacante = 104,
                Titulo = "Practicante Web (Oferta Cerrada)",
                Empresa = "InnovaSoft",
                Activa = false,
                FechaLimite = DateTime.Today.AddDays(-3)
            });
        }

        private void CargarPostulacionesDemo()
        {
            _postulaciones.Add(new Postulacion
            {
                IdPostulacion = _secuenciaId++,
                IdVacante = 101,
                TituloVacante = "Desarrollador Junior .NET",
                Empresa = "TechSolutions S.A.",
                Identificacion = "0954123890",
                NombresPostulante = "Carlos Mendoza Ruiz",
                Correo = "carlos.mendoza@email.com",
                TipoPerfil = "Estudiante",
                NombreCurriculum = "CV_CarlosMendoza.pdf",
                RutaCurriculum = @"C:\Users\Carlos\CV_CarlosMendoza.pdf",
                FechaPostulacion = DateTime.Now.AddDays(-1),
                Estado = "En revisión",
                ObservacionEmpresa = "Perfil académico acorde a la vacante."
            });
        }

        // --- Validaciones ---

        public bool PermitirSoloLetras(char caracter)
        {
            return char.IsLetter(caracter) || char.IsWhiteSpace(caracter) || char.IsControl(caracter);
        }

        public bool PermitirSoloNumeros(char caracter)
        {
            return char.IsDigit(caracter) || char.IsControl(caracter);
        }

        public bool IdentificacionValida(string identificacion)
        {
            if (string.IsNullOrWhiteSpace(identificacion)) return false;
            string valor = identificacion.Trim();
            return valor.Length == 10 && valor.All(char.IsDigit);
        }

        public bool CorreoValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo)) return false;
            try
            {
                MailAddress email = new(correo.Trim());
                return email.Address == correo.Trim();
            }
            catch
            {
                return false;
            }
        }

        public bool CamposObligatoriosCompletos(Vacante? vacante, string identificacion, string nombres, string correo, string tipoPerfil, string rutaCv)
        {
            return vacante != null
                && !string.IsNullOrWhiteSpace(identificacion)
                && !string.IsNullOrWhiteSpace(nombres)
                && !string.IsNullOrWhiteSpace(correo)
                && !string.IsNullOrWhiteSpace(tipoPerfil)
                && !string.IsNullOrWhiteSpace(rutaCv);
        }

        public bool OfertaEstaVigente(Vacante? vacante)
        {
            return vacante != null && vacante.EstaVigente;
        }

        public bool ExistePostulacionDuplicada(int idVacante, string identificacion)
        {
            string idLimpio = identificacion.Trim();
            return _postulaciones.Any(p => p.IdVacante == idVacante &&
                                           p.Identificacion.Equals(idLimpio, StringComparison.OrdinalIgnoreCase));
        }

        // --- Gestión ---

        public List<Vacante> ObtenerVacantes() => _vacantes.ToList();

        public List<Postulacion> ObtenerPostulaciones() =>
            _postulaciones.OrderByDescending(p => p.FechaPostulacion).ToList();

        public List<Postulacion> FiltrarPostulaciones(string criterio, string estado)
        {
            IEnumerable<Postulacion> query = _postulaciones;

            if (!string.IsNullOrWhiteSpace(criterio))
            {
                string texto = criterio.Trim().ToLower();
                query = query.Where(p => p.NombresPostulante.ToLower().Contains(texto)
                                      || p.Identificacion.Contains(texto)
                                      || p.TituloVacante.ToLower().Contains(texto));
            }

            if (!string.IsNullOrWhiteSpace(estado) && estado != "Todos")
            {
                query = query.Where(p => p.Estado.Equals(estado, StringComparison.OrdinalIgnoreCase));
            }

            return query.OrderByDescending(p => p.FechaPostulacion).ToList();
        }

        public Postulacion RegistrarPostulacion(Vacante vacante, string identificacion, string nombres, string correo, string tipoPerfil, string rutaCv)
        {
            Postulacion nueva = new()
            {
                IdPostulacion = _secuenciaId++,
                IdVacante = vacante.IdVacante,
                TituloVacante = vacante.Titulo,
                Empresa = vacante.Empresa,
                Identificacion = identificacion.Trim(),
                NombresPostulante = nombres.Trim(),
                Correo = correo.Trim(),
                TipoPerfil = tipoPerfil.Trim(),
                RutaCurriculum = rutaCv.Trim(),
                NombreCurriculum = Path.GetFileName(rutaCv.Trim()),
                FechaPostulacion = DateTime.Now,
                Estado = "Recibida",
                ObservacionEmpresa = "Pendiente de revisión por la empresa."
            };

            _postulaciones.Add(nueva);
            return nueva;
        }

        public bool ActualizarEstadoPostulacion(int idPostulacion, string nuevoEstado, string observacion)
        {
            Postulacion? postulacion = _postulaciones.FirstOrDefault(p => p.IdPostulacion == idPostulacion);
            if (postulacion == null) return false;

            postulacion.Estado = nuevoEstado;
            postulacion.ObservacionEmpresa = string.IsNullOrWhiteSpace(observacion)
                ? $"Estado actualizado a {nuevoEstado}."
                : observacion.Trim();
            return true;
        }
    }
}
