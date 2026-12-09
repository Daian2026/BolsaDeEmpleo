using BolsaEmpleos_AcostaTorres.Controlador;
using BolsaEmpleos_AcostaTorres.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BolsaEmpleos_AcostaTorres.Vista
{
    public partial class FrmUsuario : Form
    {
        private readonly UsuarioControlador controlador;
        private int idSeleccionado = -1;
        public FrmUsuario()
        {
            InitializeComponent();
            controlador = new UsuarioControlador();
            ConfigurarInicial();
            ActualizarTabla();
        }
        private void ConfigurarInicial()
        {
            cboRol.Items.Clear();
            cboRol.Items.AddRange(new string[] { "Seleccione...", "Estudiante", "Graduado", "Empresa", "Administrador" });
            cboRol.SelectedIndex = 0;
            cboRol.DropDownStyle = ComboBoxStyle.DropDownList;

            txtClave.PasswordChar = '*';
            txtDatoExtra.Enabled = false;
            btnRegistrar.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            btnCancelar.Enabled = true;
        }
        private void txtCedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                errProvider.SetError(txtCedula, "Solo se permiten números.");
            }
            else
            {
                errProvider.SetError(txtCedula, "");
            }
        }

        private void txtNombres_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                errProvider.SetError(txtNombres, "Ingrese únicamente letras y espacios.");
            }
            else
            {
                errProvider.SetError(txtNombres, "");
            }
        }

        private void txtNombres_TextChanged(object sender, EventArgs e)
        {
            int pos = txtNombres.SelectionStart;
            txtNombres.Text = txtNombres.Text.ToUpper();
            txtNombres.SelectionStart = pos;
        }

        private void txtCorreo_Validating(object sender, CancelEventArgs e)
        {
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrEmpty(correo))
            {
                errProvider.SetError(txtCorreo, "El correo electrónico es obligatorio.");
            }
            else if (!correo.Contains("@") || !correo.Contains("."))
            {
                errProvider.SetError(txtCorreo, "Ingrese un correo válido (ejemplo: usuario@gmail.com).");
            }
            else
            {
                errProvider.SetError(txtCorreo, "");
            }
        }

        private void txtClave_Leave(object sender, EventArgs e)
        {
            if (txtClave.Text.Length < 6 || txtClave.Text.Length > 15)
            {
                errProvider.SetError(txtClave, "La contraseña debe tener entre 6 y 15 caracteres.");
            }
            else
            {
                errProvider.SetError(txtClave, "");
            }
        }

        private void cboRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboRol.SelectedIndex < 0 || cboRol.SelectedItem == null)
            {
                txtDatoExtra.Enabled = false;
                txtDatoExtra.Clear();
                return;
            }

            string rol = cboRol.SelectedItem.ToString();

            if (rol == "Seleccione...")
            {
                errProvider.SetError(cboRol, "Debe seleccionar un rol de usuario.");
                txtDatoExtra.Enabled = false;
                txtDatoExtra.Clear();
            }
            else if (rol == "Administrador")
            {
                errProvider.SetError(cboRol, "");
                txtDatoExtra.Enabled = false;
                txtDatoExtra.Text = "N/A";
            }
            else
            {
                errProvider.SetError(cboRol, "");
                txtDatoExtra.Enabled = true;
                txtDatoExtra.Clear();
            }
        }

        private void txtDatoExtra_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                errProvider.SetError(txtDatoExtra, "Solo se permiten caracteres alfanuméricos.");
            }
            else
            {
                errProvider.SetError(txtDatoExtra, "");
            }
        }

        private void chkAcepto_CheckedChanged(object sender, EventArgs e)
        {
            btnRegistrar.Enabled = chkAcepto.Checked && idSeleccionado == -1;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario nuevo = new Usuario
                {
                    Cedula = txtCedula.Text.Trim(),
                    Nombres = txtNombres.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Clave = txtClave.Text,
                    Rol = cboRol.SelectedItem.ToString(),
                    DatoExtra = txtDatoExtra.Text.Trim(),
                    Activo = true
                };

                controlador.AgregarUsuario(nuevo);
                ActualizarTabla();
                MessageBox.Show("Usuario registrado correctamente en el sistema.", "Registro Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        
        private void LimpiarCampos()
        {
            idSeleccionado = -1;
            txtCedula.Clear();
            txtNombres.Clear();
            txtCorreo.Clear();
            txtClave.Clear();
            cboRol.SelectedIndex = 0;
            txtDatoExtra.Clear();
            chkAcepto.Checked = false;
            btnRegistrar.Enabled = false;
            btnEditar.Enabled = false;
            btnEliminar.Enabled = false;
            errProvider.Clear();
        }

        private void btnCancelar_Click_1(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1) return;

            try
            {
                Usuario editado = new Usuario
                {
                    Id = idSeleccionado,
                    Cedula = txtCedula.Text.Trim(),
                    Nombres = txtNombres.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Clave = txtClave.Text,
                    Rol = cboRol.SelectedItem.ToString(),
                    DatoExtra = txtDatoExtra.Text.Trim(),
                    Activo = true
                };

                if (controlador.ModificarUsuario(editado))
                {
                    ActualizarTabla();
                    MessageBox.Show("Usuario actualizado correctamente.", "Actualización Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == -1) return;

            if (MessageBox.Show("¿Desea eliminar el usuario seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                controlador.EliminarUsuario(idSeleccionado);
                ActualizarTabla();
                LimpiarCampos();
            }
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void ActualizarTabla()
        {
            var usuarios = controlador.ObtenerUsuarios() ?? new List<Usuario>();
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = new BindingList<Usuario>(usuarios);

            if (dgvUsuarios.Columns["Clave"] != null)
                dgvUsuarios.Columns["Clave"].Visible = false;
            if (dgvUsuarios.Columns["Id"] != null)
                dgvUsuarios.Columns["Id"].HeaderText = "ID";
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvUsuarios.Rows.Count)
                return;

            if (dgvUsuarios.Rows[e.RowIndex].DataBoundItem is Usuario sel)
            {
                idSeleccionado = sel.Id;
                txtCedula.Text = sel.Cedula ?? string.Empty;
                txtNombres.Text = sel.Nombres ?? string.Empty;
                txtCorreo.Text = sel.Correo ?? string.Empty;
                txtClave.Text = sel.Clave ?? string.Empty;

                if (!string.IsNullOrEmpty(sel.Rol) && cboRol.Items.Contains(sel.Rol))
                    cboRol.SelectedItem = sel.Rol;
                else
                    cboRol.SelectedIndex = 0;

                txtDatoExtra.Text = sel.DatoExtra ?? string.Empty;

                btnRegistrar.Enabled = false;
                btnEditar.Enabled = true;
                btnEliminar.Enabled = true;
            }
        }
    }
}
