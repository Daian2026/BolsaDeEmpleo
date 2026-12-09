using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace ProyectoGrupo4
{
    public partial class FrmRegistroVentas : Form
    {
        public FrmRegistroVentas()
        {
            InitializeComponent();
            ActualizarResumen();
        }

        // Control: txtNumeroFactura | Evento: KeyPress
        // Validación: Permitir únicamente números
        private void txtNumeroFactura_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Control: txtNumeroFactura | Evento: Validating
        // Validación: Validar campo obligatorio y formato numérico de factura
        private void txtNumeroFactura_Validating(object sender, CancelEventArgs e)
        {
            string factura = txtNumeroFactura.Text.Trim();
            if (string.IsNullOrEmpty(factura) || factura.Length < 4)
            {
                errorProvider1.SetError(txtNumeroFactura, "Ingrese un número de factura válido (mínimo 4 dígitos).");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtNumeroFactura, string.Empty);
            }
            ActualizarResumen();
        }

        // Control: txtCajero | Evento: KeyPress
        // Validación: Permitir únicamente letras y espacios
        private void txtCajero_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsLetter(e.KeyChar) &&
                !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Control: txtSubtotal | Evento: KeyPress
        // Validación: Controlar ingreso de valores decimales
        private void txtSubtotal_KeyPress(object sender, KeyPressEventArgs e)
        {
            char sep = Convert.ToChar(
                CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator);

            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != sep)
            {
                e.Handled = true;
            }

            if (e.KeyChar == sep && txtSubtotal.Text.Contains(sep.ToString()))
            {
                e.Handled = true;
            }
        }

        // Control: nudUnidades | Evento: ValueChanged
        // Validación: Validar rango de valores numéricos (1 a 50)
        private void nudUnidades_ValueChanged(object sender, EventArgs e)
        {
            if (nudUnidades.Value < 1 || nudUnidades.Value > 50)
            {
                errorProvider1.SetError(nudUnidades, "Las unidades por venta deben estar entre 1 y 50.");
            }
            else
            {
                errorProvider1.SetError(nudUnidades, string.Empty);
            }
            ActualizarResumen();
        }

        // Control: cboMetodoPago | Evento: SelectedIndexChanged
        // Validación: Controlar selección de lista y habilitar/deshabilitar control de referencia
        private void cboMetodoPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboMetodoPago.SelectedIndex < 0)
            {
                errorProvider1.SetError(cboMetodoPago, "Seleccione un método de pago.");
                txtReferenciaPago.Enabled = false;
                ActualizarResumen();
                return;
            }

            errorProvider1.SetError(cboMetodoPago, string.Empty);
            string metodo = cboMetodoPago.SelectedItem.ToString();
            bool requiereRef = metodo == "Tarjeta" || metodo == "Transferencia";

            txtReferenciaPago.Enabled = requiereRef;
            if (!requiereRef)
            {
                txtReferenciaPago.Clear();
                errorProvider1.SetError(txtReferenciaPago, string.Empty);
            }
            ActualizarResumen();
        }

        private void ActualizarResumen()
        {
            lblResFacturaVal.Text = string.IsNullOrWhiteSpace(txtNumeroFactura.Text) ? "—" : txtNumeroFactura.Text.Trim();
            lblResCajeroVal.Text = string.IsNullOrWhiteSpace(txtCajero.Text) ? "—" : txtCajero.Text.Trim();
            lblResSubtotalVal.Text = string.IsNullOrWhiteSpace(txtSubtotal.Text) ? "$ 0.00" : "$ " + txtSubtotal.Text.Trim();
            lblResUnidadesVal.Text = nudUnidades.Value.ToString();
            lblResMetodoVal.Text = cboMetodoPago.SelectedIndex >= 0 ? cboMetodoPago.SelectedItem.ToString() : "—";
        }

        private void Campos_TextChanged(object sender, EventArgs e)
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

            if (string.IsNullOrWhiteSpace(txtCajero.Text) ||
                string.IsNullOrWhiteSpace(txtSubtotal.Text) ||
                cboMetodoPago.SelectedIndex < 0)
            {
                MessageBox.Show("Complete todos los campos obligatorios.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtReferenciaPago.Enabled && string.IsNullOrWhiteSpace(txtReferenciaPago.Text))
            {
                errorProvider1.SetError(txtReferenciaPago, "Ingrese el número de referencia.");
                return;
            }

            errorProvider1.SetError(txtReferenciaPago, string.Empty);
            ActualizarResumen();
            MessageBox.Show("Venta registrada correctamente.",
                "Registro de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNumeroFactura.Clear();
            txtCajero.Clear();
            txtSubtotal.Clear();
            nudUnidades.Value = 1;
            cboMetodoPago.SelectedIndex = -1;
            txtReferenciaPago.Clear();
            txtReferenciaPago.Enabled = false;
            errorProvider1.Clear();
            ActualizarResumen();
            txtNumeroFactura.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
