using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BolsaEmpleos_AcostaTorres.Modelo
{
    public class UsuarioModelo
    {
        private readonly List<Usuario> listaUsuarios = new List<Usuario>();
        private int siguienteId = 1;

        public void Agregar(Usuario usuario)
        {
            Validar(usuario);
            usuario.Id = siguienteId++;
            listaUsuarios.Add(usuario);
        }

        public List<Usuario> Listar()
        {
            return listaUsuarios;
        }

        public Usuario BuscarPorId(int id)
        {
            return listaUsuarios.FirstOrDefault(u => u.Id == id);
        }

        public bool Modificar(Usuario usuario)
        {
            Usuario existente = BuscarPorId(usuario.Id);
            if (existente == null) return false;

            Validar(usuario);
            existente.Cedula = usuario.Cedula;
            existente.Nombres = usuario.Nombres;
            existente.Correo = usuario.Correo;
            existente.Clave = usuario.Clave;
            existente.Rol = usuario.Rol;
            existente.DatoExtra = usuario.DatoExtra;
            existente.Activo = usuario.Activo;
            return true;
        }

        public bool Eliminar(int id)
        {
            Usuario usuario = BuscarPorId(id);
            if (usuario == null) return false;

            listaUsuarios.Remove(usuario);
            return true;
        }

        public void Validar(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Cedula) || usuario.Cedula.Length != 10)
                throw new ArgumentException("La cédula debe tener exactamente 10 dígitos.");
            if (string.IsNullOrWhiteSpace(usuario.Nombres))
                throw new ArgumentException("Debe ingresar los nombres completos.");
            if (string.IsNullOrWhiteSpace(usuario.Correo) || !usuario.Correo.Contains("@"))
                throw new ArgumentException("Debe ingresar un correo electrónico válido.");
            if (string.IsNullOrWhiteSpace(usuario.Clave) || usuario.Clave.Length < 6)
                throw new ArgumentException("La contraseña debe tener al menos 6 caracteres.");
            if (string.IsNullOrWhiteSpace(usuario.Rol) || usuario.Rol == "Seleccione...")
                throw new ArgumentException("Debe seleccionar un rol válido.");
        }
    }
}
