using System.ComponentModel;
using System.Diagnostics;
using Gestion_Postulacion.Controllers;
using Gestion_Postulacion.Models;

namespace Gestion_Postulacion
{
    public partial class Form1 : Form
    {
        private readonly PostulacionController controlador = new();
        private int idPostulacionSeleccionada = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbVacante.DataSource = controlador.ObtenerVacantes();

            cmbTipoPerfil.Items.AddRange(new object[] { "Estudiante", "Graduado" });
            cmbTipoPerfil.SelectedIndex = 0;

            cmbFiltroEstado.Items.AddRange(new object[] { "Todos", "Recibida", "En revisión", "Aceptada", "Rechazada" });
            cmbFiltroEstado.SelectedIndex = 0;

            cmbNuevoEstado.Items.AddRange(new object[] { "Recibida", "En revisión", "Aceptada", "Rechazada" });
            cmbNuevoEstado.SelectedIndex = 0;

            ActualizarResumenOferta();
            CargarTablas();
        }

        private void ActualizarResumenOferta()
        {
            if (cmbVacante.SelectedItem is Vacante vacante)
            {
                lblValVacante.Text = vacante.Titulo;
                lblValEmpresa.Text = vacante.Empresa;
                lblValFechaLimite.Text = vacante.FechaLimite.ToString("dd/MM/yyyy");

                if (controlador.OfertaEstaVigente(vacante))
                {
                    lblValEstado.Text = "Vigente";
                    lblValEstado.ForeColor = Color.FromArgb(14, 107, 119);
                }
                else
                {
                    lblValEstado.Text = "No vigente / Cerrada";
                    lblValEstado.ForeColor = Color.Firebrick;
                }
            }
        }

        private void CargarTablas()
        {
            dgvHistorial.DataSource = null;
            dgvHistorial.DataSource = controlador.FiltrarPostulaciones(txtBuscarHistorial.Text, cmbFiltroEstado.Text);
            FormatearColumnas(dgvHistorial);

            dgvEmpresa.DataSource = null;
            dgvEmpresa.DataSource = controlador.ObtenerPostulaciones();
            FormatearColumnas(dgvEmpresa);
        }

        private void FormatearColumnas(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0) return;

            if (dgv.Columns.Contains("IdPostulacion")) dgv.Columns["IdPostulacion"]!.HeaderText = "ID";
            if (dgv.Columns.Contains("IdVacante")) dgv.Columns["IdVacante"]!.Visible = false;
            if (dgv.Columns.Contains("RutaCurriculum")) dgv.Columns["RutaCurriculum"]!.Visible = false;
            if (dgv.Columns.Contains("TituloVacante")) dgv.Columns["TituloVacante"]!.HeaderText = "Vacante";
            if (dgv.Columns.Contains("Identificacion")) dgv.Columns["Identificacion"]!.HeaderText = "Cédula / ID";
            if (dgv.Columns.Contains("NombresPostulante")) dgv.Columns["NombresPostulante"]!.HeaderText = "Postulante";
            if (dgv.Columns.Contains("TipoPerfil")) dgv.Columns["TipoPerfil"]!.HeaderText = "Perfil";
            if (dgv.Columns.Contains("NombreCurriculum")) dgv.Columns["NombreCurriculum"]!.HeaderText = "Currículum";
            if (dgv.Columns.Contains("FechaPostulacion"))
            {
                dgv.Columns["FechaPostulacion"]!.HeaderText = "Fecha Envío";
                dgv.Columns["FechaPostulacion"]!.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgv.Columns.Contains("ObservacionEmpresa")) dgv.Columns["ObservacionEmpresa"]!.HeaderText = "Observación";
        }

        // --- Validaciones de entrada ---

        private void textBox1_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!controlador.PermitirSoloNumeros(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(textBox1, "Solo se permiten números.");
            }
            else
            {
                errorProvider1.SetError(textBox1, "");
            }
        }

        private void textBox1_Validating(object? sender, CancelEventArgs e)
        {
            string id = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(id)) return;

            if (!controlador.IdentificacionValida(id))
            {
                errorProvider1.SetError(textBox1, "La identificación debe contener 10 dígitos.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(textBox1, "");
            }
        }

        private void textBox2_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!controlador.PermitirSoloLetras(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(textBox2, "Solo se permiten letras y espacios.");
            }
            else
            {
                errorProvider1.SetError(textBox2, "");
            }
        }

        private void textBox3_Validating(object? sender, CancelEventArgs e)
        {
            string correo = textBox3.Text.Trim();
            if (string.IsNullOrWhiteSpace(correo)) return;

            if (!controlador.CorreoValido(correo))
            {
                errorProvider1.SetError(textBox3, "Ingresa un correo electrónico válido.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(textBox3, "");
            }
        }

        private void cmbVacante_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ActualizarResumenOferta();
        }

        private void cmbTipoPerfil_SelectedIndexChanged(object? sender, EventArgs e)
        {
            lblValPostulante.Text = cmbTipoPerfil.Text;
        }

        // --- Adjuntar CV y Postular ---

        private void btnAdjuntar_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog dialog = new();
            dialog.Title = "Seleccionar Currículum Vitae";
            dialog.Filter = "Documentos PDF o Word (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx|Todos los archivos (*.*)|*.*";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtCurriculum.Text = dialog.FileName;
                errorProvider1.SetError(txtCurriculum, "");
            }
        }

        private void btnPostular_Click(object? sender, EventArgs e)
        {
            Vacante? vacante = cmbVacante.SelectedItem as Vacante;

            if (!controlador.CamposObligatoriosCompletos(vacante, textBox1.Text, textBox2.Text, textBox3.Text, cmbTipoPerfil.Text, txtCurriculum.Text))
            {
                MessageBox.Show("Debes completar todos los campos obligatorios y adjuntar tu currículum.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!controlador.IdentificacionValida(textBox1.Text))
            {
                MessageBox.Show("La identificación debe tener exactamente 10 dígitos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (!controlador.CorreoValido(textBox3.Text))
            {
                MessageBox.Show("El correo electrónico ingresado no es válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }

            if (!controlador.OfertaEstaVigente(vacante))
            {
                MessageBox.Show("La oferta seleccionada no está vigente o ya superó su fecha límite.", "Oferta no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (controlador.ExistePostulacionDuplicada(vacante!.IdVacante, textBox1.Text))
            {
                MessageBox.Show("Ya existe una postulación registrada con esta identificación para la vacante seleccionada.", "Postulación duplicada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Postulacion registrada = controlador.RegistrarPostulacion(
                vacante,
                textBox1.Text,
                textBox2.Text,
                textBox3.Text,
                cmbTipoPerfil.Text,
                txtCurriculum.Text
            );

            CargarTablas();
            LimpiarCampos();

            MessageBox.Show(
                $"Postulación #{registrada.IdPostulacion} registrada correctamente el {registrada.FechaPostulacion:dd/MM/yyyy HH:mm}.{Environment.NewLine}Estado inicial: {registrada.Estado}.",
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            txtCurriculum.Clear();
            errorProvider1.Clear();
            if (cmbTipoPerfil.Items.Count > 0) cmbTipoPerfil.SelectedIndex = 0;
        }

        // --- Historial y Revisión de Empresa ---

        private void txtBuscarHistorial_TextChanged(object? sender, EventArgs e)
        {
            CargarTablas();
        }

        private void cmbFiltroEstado_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CargarTablas();
        }

        private void dgvEmpresa_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvEmpresa.CurrentRow?.DataBoundItem is Postulacion post)
            {
                idPostulacionSeleccionada = post.IdPostulacion;
                txtCandidatoSeleccionado.Text = $"{post.NombresPostulante} ({post.TipoPerfil}) - {post.TituloVacante}";
                cmbNuevoEstado.SelectedItem = post.Estado;
                txtObservacionEmpresa.Text = post.ObservacionEmpresa;
            }
        }

        private void btnActualizarEstado_Click(object? sender, EventArgs e)
        {
            if (idPostulacionSeleccionada == -1)
            {
                MessageBox.Show("Selecciona un candidato de la tabla para actualizar su estado.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (controlador.ActualizarEstadoPostulacion(idPostulacionSeleccionada, cmbNuevoEstado.Text, txtObservacionEmpresa.Text))
            {
                CargarTablas();
                MessageBox.Show($"Estado actualizado a '{cmbNuevoEstado.Text}'.", "Revisión de Empresa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnVerCV_Click(object? sender, EventArgs e)
        {
            if (dgvEmpresa.CurrentRow?.DataBoundItem is Postulacion post)
            {
                if (File.Exists(post.RutaCurriculum))
                {
                    Process.Start(new ProcessStartInfo(post.RutaCurriculum) { UseShellExecute = true });
                }
                else
                {
                    MessageBox.Show($"Archivo registrado: {post.NombreCurriculum}{Environment.NewLine}Ruta: {post.RutaCurriculum}", "Detalle del Currículum", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // --- Navegación Lateral ---

        private void btnInicio_Click(object? sender, EventArgs e) => tabPostular.SelectedIndex = 0;
        private void button1_Click(object? sender, EventArgs e) => tabPostular.SelectedIndex = 0;
        private void button2_Click(object? sender, EventArgs e) => tabPostular.SelectedIndex = 1;
        private void button3_Click(object? sender, EventArgs e) => tabPostular.SelectedIndex = 2;
        private void btnSalir_Click(object? sender, EventArgs e) => Close();

        private void btnCerrarSesion_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Sesión cerrada.", "Sistema", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
    }
}
