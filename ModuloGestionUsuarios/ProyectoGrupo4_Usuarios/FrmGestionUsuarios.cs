using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace ProyectoGrupo4
{
    public partial class FrmGestionUsuarios : Form
    {
        public FrmGestionUsuarios()
        {
            InitializeComponent();
            dtpVencimiento.Enabled = chkCuentaTemporal.Checked;
            ActualizarResumen();
        }

        // Control: txtUsuario | Evento: KeyPress
        // Validación: Permitir únicamente caracteres alfanuméricos
        private void txtUsuario_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Control: txtUsuario | Evento: TextChanged
        // Validación: Convertir automáticamente los caracteres a minúsculas
        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            int pos = txtUsuario.SelectionStart;
            string minus = txtUsuario.Text.ToLower();
            if (txtUsuario.Text != minus)
            {
                txtUsuario.Text = minus;
                txtUsuario.SelectionStart = pos;
            }
            ActualizarResumen();
        }

        // Control: txtUsuario | Evento: Validating
        // Validación: Validar campo obligatorio
        private void txtUsuario_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || txtUsuario.Text.Trim().Length < 4)
            {
                errorProvider1.SetError(txtUsuario, "El usuario es obligatorio y debe tener al menos 4 caracteres.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtUsuario, string.Empty);
            }
            ActualizarResumen();
        }

        // Control: txtNombreCompleto | Evento: KeyPress
        // Validación: Permitir únicamente letras y espacios
        private void txtNombreCompleto_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsLetter(e.KeyChar) &&
                !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Control: nudNivelAcceso | Evento: ValueChanged
        // Validación: Validar rango de valores numéricos (1 a 5)
        private void nudNivelAcceso_ValueChanged(object sender, EventArgs e)
        {
            if (nudNivelAcceso.Value < 1 || nudNivelAcceso.Value > 5)
            {
                errorProvider1.SetError(nudNivelAcceso, "El nivel de acceso debe estar entre 1 y 5.");
            }
            else
            {
                errorProvider1.SetError(nudNivelAcceso, string.Empty);
            }
            ActualizarResumen();
        }

        // Control: cboRol | Evento: SelectedIndexChanged
        // Validación: Controlar selección de elementos de una lista
        private void cboRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboRol.SelectedIndex < 0)
            {
                errorProvider1.SetError(cboRol, "Seleccione un rol de usuario.");
            }
            else
            {
                errorProvider1.SetError(cboRol, string.Empty);
            }
            ActualizarResumen();
        }

        // Control: chkCuentaTemporal | Evento: CheckedChanged
        // Validación: Habilitar o deshabilitar control según opción seleccionada
        private void chkCuentaTemporal_CheckedChanged(object sender, EventArgs e)
        {
            dtpVencimiento.Enabled = chkCuentaTemporal.Checked;
            ActualizarResumen();
        }

        private void ActualizarResumen()
        {
            lblResUsuarioVal.Text = string.IsNullOrWhiteSpace(txtUsuario.Text) ? "—" : txtUsuario.Text.Trim();
            lblResNombreVal.Text = string.IsNullOrWhiteSpace(txtNombreCompleto.Text) ? "—" : txtNombreCompleto.Text.Trim();
            lblResNivelVal.Text = nudNivelAcceso.Value.ToString();
            lblResRolVal.Text = cboRol.SelectedIndex >= 0 ? cboRol.SelectedItem.ToString() : "—";
            lblResTipoCuentaVal.Text = chkCuentaTemporal.Checked
                ? "Temporal (" + dtpVencimiento.Value.ToShortDateString() + ")"
                : "Permanente";
        }

        private void Campos_TextOrDateChanged(object sender, EventArgs e)
        {
            ActualizarResumen();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                MessageBox.Show("Corrija los errores marcados antes de guardar.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombreCompleto.Text) || cboRol.SelectedIndex < 0)
            {
                MessageBox.Show("Complete el nombre completo y seleccione un rol.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ActualizarResumen();
            MessageBox.Show("Usuario guardado correctamente.",
                "Gestión de Usuarios", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtUsuario.Clear();
            txtNombreCompleto.Clear();
            nudNivelAcceso.Value = 1;
            cboRol.SelectedIndex = -1;
            chkCuentaTemporal.Checked = false;
            dtpVencimiento.Value = DateTime.Today.AddDays(30);
            dtpVencimiento.Enabled = false;
            errorProvider1.Clear();
            ActualizarResumen();
            txtUsuario.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
