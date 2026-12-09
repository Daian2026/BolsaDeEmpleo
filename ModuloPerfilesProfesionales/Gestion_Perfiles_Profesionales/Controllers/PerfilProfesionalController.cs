using System;
using Gestion_Perfiles_Profesionales.Models;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Linq;

namespace Gestion_Perfiles_Profesionales.Controllers
{
    public class PerfilProfesionalController
    {
        public bool PermitirSoloLetras(char caracter)
        {
            return char.IsLetter(caracter) 
                || char.IsWhiteSpace(caracter) 
                || char.IsControl(caracter);
        }

        public bool PermitirSoloNumeros(char caracter)
        {
            return char.IsDigit(caracter)
                || char.IsControl(caracter);
        }

        public bool CorreoValido(string correo)
        {
            try
            {
                MailAddress email = new MailAddress(correo);
                return email.Address == correo.Trim();
            }
            catch 
            { 
                return false;
            }
        }

        public bool CamposObligatoriosCompletos(
            string nombres,
            string apellidos,
            string correo,
            string telefono,
            string tipoPerfil)
        {
            return !string.IsNullOrWhiteSpace(nombres)
                && !string.IsNullOrWhiteSpace(apellidos)
                && !string.IsNullOrWhiteSpace(correo)
                && !string.IsNullOrWhiteSpace(telefono)
                && !string.IsNullOrWhiteSpace(tipoPerfil);
        }

        public bool TelefonoValido(string telefono)
        {
            return telefono.Length == 10
                && telefono.StartsWith("0")
                && telefono.All(char.IsDigit);
        }

        public List<string> ObtenerFacultades(string institucion)
        {
            List<string> facultades = new List<string>();

            if (institucion == "Universidad de Guayaquil")
            {
                facultades.Add("Ciencias Matemáticas y Físicas");
                facultades.Add("Ciencias Administrativas");
                facultades.Add("Ciencias Médicas");
            }
            else if (institucion == "Escuela Superior Politécnica")
            {
                facultades.Add("Ingeniería en Electricidad y Computación");
                facultades.Add("Ciencias de la Vida");
            }
            else if (institucion == "Universidad Católica")
            {
                facultades.Add("Ingeniería");
                facultades.Add("Economía y Administración");
            }

            return facultades;
        }

        // Obtener las carreras según la institución y facultad
        public List<string> ObtenerCarreras(string institucion, string facultad)
        {
            List<string> carreras = new List<string>();

            if (institucion == "Universidad de Guayaquil"
                && facultad == "Ciencias Matemáticas y Físicas")
            {
                carreras.Add("Ingeniería en Sistemas de Información");
                carreras.Add("Ingeniería en Software");
                carreras.Add("Ingeniería Civil");
            }
            else if (institucion == "Universidad de Guayaquil"
                && facultad == "Ciencias Administrativas")
            {
                carreras.Add("Administración de Empresas");
                carreras.Add("Contabilidad y Auditoría");
            }
            else if (institucion == "Universidad de Guayaquil"
                && facultad == "Ciencias Médicas")
            {
                carreras.Add("Medicina");
                carreras.Add("Enfermería");
            }
            else if (institucion == "Escuela Superior Politécnica"
                && facultad == "Ingeniería en Electricidad y Computación")
            {
                carreras.Add("Computación");
                carreras.Add("Electricidad");
            }
            else if (institucion == "Escuela Superior Politécnica"
                && facultad == "Ciencias de la Vida")
            {
                carreras.Add("Biología");
                carreras.Add("Nutrición");
            }
            else if (institucion == "Universidad Católica"
                && facultad == "Ingeniería")
            {
                carreras.Add("Ingeniería Civil");
                carreras.Add("Ingeniería en Sistemas");
            }
            else if (institucion == "Universidad Católica"
                && facultad == "Economía y Administración")
            {
                carreras.Add("Economía");
                carreras.Add("Administración de Empresas");
            }

            return carreras;

        }


        private List<FormacionAcademica> historial =
            new List<FormacionAcademica>();

        public List<FormacionAcademica> ObtenerHistorial()
        {
            return historial;
        }

        public void AgregarFormacion(FormacionAcademica formacion)
        {
            historial.Add(formacion);
        }

        public void ActualizarFormacion(
            int indice, FormacionAcademica formacion)
        {
            if (indice >= 0 && indice < historial.Count)
            {
                historial[indice] = formacion;
            }
        }

        public void EliminarFormacion(int indice)
        {
            if (indice >= 0 && indice < historial.Count)
            {
                historial.RemoveAt(indice);
            }
        }

        private PerfilProfesional perfilActual = new PerfilProfesional();
        private bool perfilGuardado = false;
        public void GuardarPerfil(PerfilProfesional perfil)
        {
            perfilActual = perfil;
            perfilGuardado = true;
        }

        public bool ExistePerfil()
        {
            return perfilGuardado;
        }

        public PerfilProfesional ObtenerPerfil()
        {
            return perfilActual;
        }

        public void EliminarPerfil()
        {
            perfilActual = new PerfilProfesional();
            perfilGuardado = false;
        }


    }
}
