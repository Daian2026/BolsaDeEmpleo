using BolsaEmpleos_AcostaTorres.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BolsaEmpleos_AcostaTorres.Controlador
{
    public class UsuarioControlador
    {
        private readonly UsuarioModelo modelo;

        public UsuarioControlador()
        {
            modelo = new UsuarioModelo();
        }

        public void AgregarUsuario(Usuario usuario)
        {
            modelo.Agregar(usuario);
        }

        public List<Usuario> ObtenerUsuarios()
        {
            return modelo.Listar();
        }

        public Usuario BuscarUsuario(int id)
        {
            return modelo.BuscarPorId(id);
        }

        public bool ModificarUsuario(Usuario usuario)
        {
            return modelo.Modificar(usuario);
        }

        public bool EliminarUsuario(int id)
        {
            return modelo.Eliminar(id);
        }
    }
}
