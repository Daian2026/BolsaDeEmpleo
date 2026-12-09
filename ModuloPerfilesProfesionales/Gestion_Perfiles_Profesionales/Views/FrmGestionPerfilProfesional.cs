using Gestion_Perfiles_Profesionales.Controllers;
using Gestion_Perfiles_Profesionales.Models;
using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;


namespace Gestion_Perfiles_Profesionales
{
    public partial class FrmGestionPerfilProfesional : Form
    {
        private PerfilProfesionalController controlador = new PerfilProfesionalController();
        private string rutaFoto = "";

        public FrmGestionPerfilProfesional()
        {
            InitializeComponent();

            cmbInstitucion.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbInstitucion.Items.Add("Universidad de Guayaquil");
            cmbInstitucion.Items.Add("Escuela Superior Politécnica");
            cmbInstitucion.Items.Add("Universidad Católica");
            cmbInstitucion.Items.Add("Otra");

            cmbNivelUni.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbNivelUni.Items.Add("Tercer nivel");
            cmbNivelUni.Items.Add("Cuarto nivel");
            cmbNivelUni.Items.Add("Doctorado");

            dtpInicioUni.Format = DateTimePickerFormat.Short;
            dtpFinUni.Format = DateTimePickerFormat.Short;

            cmbFacultad.Enabled = false;
            cmbCarrera.Enabled = false;
            dtpFinUni.Enabled = true;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void txtNombres_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!controlador.PermitirSoloLetras(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(txtNombres,
                    "Solo se permiten letras y espacios.");
            }
            else
            {
                errorProvider1.SetError(txtNombres, "");
            }
        }

        private void txtApellidos_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!controlador.PermitirSoloLetras(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(txtApellidos,
                    "Solo se permiten letras y espacios.");
            }
            else
            {
                errorProvider1.SetError(txtApellidos, "");
            }
        }

        private void txtCorreo_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!controlador.PermitirSoloNumeros(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(txtTelefono,
                    "Solo se permiten números.");
            }
            else
            {
                errorProvider1.SetError(txtTelefono, "");
            }
        }

        private void txtCorreo_Validating(object sender, CancelEventArgs e)
        {
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrWhiteSpace(correo))
            {
                errorProvider1.SetError(txtCorreo,
                    "El correo electrónico es obligatorio.");
                e.Cancel = true;
            }
            else if (!controlador.CorreoValido(correo))
            {
                errorProvider1.SetError(txtCorreo,
                    "Ingresa un correo electrónico válido.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtCorreo, "");
            }
        }

        private void txtTelefono_Validating(object sender, CancelEventArgs e)
        {
            string telefono = txtTelefono.Text.Trim();

            if (string.IsNullOrWhiteSpace(telefono))
            {
                errorProvider1.SetError(txtTelefono,
                    "El teléfono es obligatorio.");
                e.Cancel = true;
            }
            else if (!controlador.TelefonoValido(telefono))
            {
                errorProvider1.SetError(txtTelefono,
                    "Debe tener 10 dígitos y comenzar con 0.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(txtTelefono, "");
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            bool camposCompletos =
         controlador.CamposObligatoriosCompletos(
             txtNombres.Text,
             txtApellidos.Text,
             txtCorreo.Text,
             txtTelefono.Text,
             cmbTipoPerfil.Text);

            if (!camposCompletos)
            {
                MessageBox.Show("Debes completar todos los campos obligatorios.");
                return;
            }

            if (!controlador.CorreoValido(txtCorreo.Text.Trim()))
            {
                MessageBox.Show("El correo electrónico no es válido.");
                return;
            }

            if (!controlador.TelefonoValido(txtTelefono.Text.Trim()))
            {
                MessageBox.Show("El teléfono debe tener 10 dígitos y comenzar con 0.");
                return;
            }

            PerfilProfesional perfil = new PerfilProfesional()
            {
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                TipoPerfil = cmbTipoPerfil.Text,
                ResumenProfesional = rtxtResumen.Text.Trim(),
                Foto = rutaFoto,
                Habilidades = cmbHabilidad.Text.Trim(),
                Empresa = txtEmpresa.Text.Trim(),
                Cargo = txtCargo.Text.Trim()
            };

            controlador.GuardarPerfil(perfil);
            ActualizarResumenPerfil();

            MessageBox.Show(
                "Información personal guardada correctamente.",
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void dtpInicioUni_ValueChanged(object sender, EventArgs e)
        {
            dtpFinUni.MinDate = dtpInicioUni.Value.Date;

            if (dtpFinUni.Value.Date < dtpInicioUni.Value.Date)
            {
                dtpFinUni.Value = dtpInicioUni.Value;
            }
        }

        private void chckCarrera_CheckedChanged(object sender, EventArgs e)
        {
            if (chckCarrera.Checked)
            {
                dtpFinUni.Enabled = false;
            }
            else
            {
                dtpFinUni.Enabled = true;
            }
        }

        private void cmbInstitucion_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbFacultad.Items.Clear();
            cmbCarrera.Items.Clear();

            cmbFacultad.Text = "";
            cmbCarrera.Text = "";

            if (cmbInstitucion.SelectedIndex != -1)
            {
                string institucion = cmbInstitucion.Text;

                List<string> facultades =
                    controlador.ObtenerFacultades(institucion);

                cmbFacultad.Items.AddRange(facultades.ToArray());

                cmbFacultad.Enabled = true;
            }
            else
            {
                cmbFacultad.Enabled = false;
                cmbCarrera.Enabled = false;
            }

            cmbCarrera.Enabled = false;
        }

        private void cmbFacultad_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbCarrera.Items.Clear();
            cmbCarrera.Text = "";

            if (cmbFacultad.SelectedIndex != -1)
            {
                string institucion = cmbInstitucion.Text;
                string facultad = cmbFacultad.Text;

                List<string> carreras =
                    controlador.ObtenerCarreras(institucion, facultad);

                cmbCarrera.Items.AddRange(carreras.ToArray());

                cmbCarrera.Enabled = true;
            }
            else
            {
                cmbCarrera.Enabled = false;
            }
        }

        private void CargarHistorial()
        {
            dgvHistorial.Rows.Clear();

            foreach (var formacion in controlador.ObtenerHistorial())
            {
                dgvHistorial.Rows.Add(
                    formacion.Institucion,
                    formacion.Facultad,
                    formacion.Carrera,
                    formacion.Nivel,
                    formacion.FechaInicio.ToShortDateString(),
                    formacion.EnCurso
                        ? "En curso"
                        : formacion.FechaFin.ToShortDateString()
                );
            }
        }

        private void btnAddUni_Click(object sender, EventArgs e)
        {
            if (cmbInstitucion.SelectedIndex == -1 ||
                 cmbFacultad.SelectedIndex == -1 ||
                 cmbCarrera.SelectedIndex == -1 ||
                 cmbNivelUni.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Debes completar todos los campos académicos.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!chckCarrera.Checked &&
              dtpFinUni.Value.Date < dtpInicioUni.Value.Date)
            {
                MessageBox.Show(
                    "La fecha de finalización no puede ser anterior al inicio.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            FormacionAcademica nuevaFormacion = new FormacionAcademica()
            {
                Institucion = cmbInstitucion.Text,
                Facultad = cmbFacultad.Text,
                Carrera = cmbCarrera.Text,
                Nivel = cmbNivelUni.Text,
                FechaInicio = dtpInicioUni.Value,
                FechaFin = dtpFinUni.Value,
                EnCurso = chckCarrera.Checked
            };

            controlador.AgregarFormacion(nuevaFormacion);

            CargarHistorial();

            MessageBox.Show(
                "Formación académica agregada correctamente.",
                "Registro exitoso",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

        }

        private int indiceSeleccionado = -1;

        private void dgvHistorial_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                indiceSeleccionado = e.RowIndex;

                FormacionAcademica formacion =
                    controlador.ObtenerHistorial()[indiceSeleccionado];

                cmbInstitucion.SelectedItem = formacion.Institucion;

                cmbFacultad.SelectedItem = formacion.Facultad;

                cmbCarrera.SelectedItem = formacion.Carrera;

                cmbNivelUni.SelectedItem = formacion.Nivel;

                dtpInicioUni.Value = formacion.FechaInicio;

                dtpFinUni.Value = formacion.EnCurso
                    ? DateTime.Today
                    : formacion.FechaFin;

                chckCarrera.Checked = formacion.EnCurso;
            }
        }

        private void btnUpdateUni_Click(object sender, EventArgs e)
        {
            if (indiceSeleccionado == -1)
            {
                MessageBox.Show(
                    "Primero debes seleccionar un registro del historial.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cmbInstitucion.SelectedIndex == -1 ||
                cmbFacultad.SelectedIndex == -1 ||
                cmbCarrera.SelectedIndex == -1 ||
                cmbNivelUni.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Debes completar todos los campos académicos.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!chckCarrera.Checked &&
                dtpFinUni.Value.Date < dtpInicioUni.Value.Date)
            {
                MessageBox.Show(
                    "La fecha de finalización no puede ser anterior al inicio.",
                    "Validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            FormacionAcademica formacionActualizada =
                new FormacionAcademica()
                {
                    Institucion = cmbInstitucion.Text,
                    Facultad = cmbFacultad.Text,
                    Carrera = cmbCarrera.Text,
                    Nivel = cmbNivelUni.Text,
                    FechaInicio = dtpInicioUni.Value,
                    FechaFin = dtpFinUni.Value,
                    EnCurso = chckCarrera.Checked
                };

            controlador.ActualizarFormacion(
                indiceSeleccionado,
                formacionActualizada);

            CargarHistorial();

            indiceSeleccionado = -1;

            MessageBox.Show(
                "Registro actualizado correctamente.",
                "Actualización exitosa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnDeleteUni_Click(object sender, EventArgs e)
        {
            if (indiceSeleccionado == -1)
            {
                MessageBox.Show(
                    "Selecciona un registro que deseas eliminar.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult respuesta = MessageBox.Show(
        "¿Estás seguro de eliminar esta formación académica?",
        "Confirmar eliminación",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                controlador.EliminarFormacion(indiceSeleccionado);

                CargarHistorial();

                indiceSeleccionado = -1;

                LimpiarFormacion();

                MessageBox.Show(
                    "Registro eliminado correctamente.",
                    "Eliminación exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }


        private void LimpiarFormacion()
        {
            cmbInstitucion.SelectedIndex = -1;
            cmbInstitucion.Text = "";

            cmbFacultad.Items.Clear();
            cmbFacultad.Text = "";
            cmbFacultad.Enabled = false;

            cmbCarrera.Items.Clear();
            cmbCarrera.Text = "";
            cmbCarrera.Enabled = false;

            cmbNivelUni.SelectedIndex = -1;
            cmbNivelUni.Text = "";

            dtpInicioUni.Value = DateTime.Today;
            dtpFinUni.MinDate = dtpInicioUni.MinDate;
            dtpFinUni.Value = DateTime.Today;

            chckCarrera.Checked = false;

            indiceSeleccionado = -1;

            dgvHistorial.ClearSelection();
        }

        private void btnLimpiarUni_Click(object sender, EventArgs e)
        {
            LimpiarFormacion();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (!controlador.ExistePerfil())
            {
                MessageBox.Show(
                    "Primero debes guardar la información personal.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!controlador.CamposObligatoriosCompletos(
                txtNombres.Text,
                txtApellidos.Text,
                txtCorreo.Text,
                txtTelefono.Text,
                cmbTipoPerfil.Text))
            {
                MessageBox.Show("Completa todos los campos obligatorios.");
                return;
            }

            if (!controlador.CorreoValido(txtCorreo.Text.Trim()))
            {
                MessageBox.Show("El correo electrónico no es válido.");
                return;
            }

            if (!controlador.TelefonoValido(txtTelefono.Text.Trim()))
            {
                MessageBox.Show("El teléfono debe tener 10 dígitos y comenzar con 0.");
                return;
            }

            PerfilProfesional perfil = new PerfilProfesional()
            {
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                TipoPerfil = cmbTipoPerfil.Text,
                ResumenProfesional = rtxtResumen.Text.Trim(),
                Foto = rutaFoto,
                Habilidades = cmbHabilidad.Text.Trim(),
                Empresa = txtEmpresa.Text.Trim(),
                Cargo = txtCargo.Text.Trim()
            };

            controlador.GuardarPerfil(perfil);
            ActualizarResumenPerfil();

            MessageBox.Show(
                "Información personal actualizada correctamente.",
                "Actualización exitosa",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void CargarPerfil()
        {
            if (!controlador.ExistePerfil())
            {
                MessageBox.Show("No hay ningún perfil guardado.");
                return;
            }

            PerfilProfesional perfil = controlador.ObtenerPerfil();

            txtNombres.Text = perfil.Nombres;
            txtApellidos.Text = perfil.Apellidos;
            txtCorreo.Text = perfil.Correo;
            txtTelefono.Text = perfil.Telefono;
            cmbTipoPerfil.Text = perfil.TipoPerfil;
            rtxtResumen.Text = perfil.ResumenProfesional;

            rutaFoto = perfil.Foto;

            if (!string.IsNullOrWhiteSpace(rutaFoto)
                && System.IO.File.Exists(rutaFoto))
            {
                pictImagen.Image?.Dispose();

                using (Image imagen = Image.FromFile(rutaFoto))
                {
                    pictImagen.Image = new Bitmap(imagen);
                }

                pictImagen.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarDatosPersonales();
        }

        private void LimpiarDatosPersonales()
        {
            txtNombres.Clear();
            txtApellidos.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            rtxtResumen.Clear();

            cmbTipoPerfil.SelectedIndex = -1;

            pictImagen.Image?.Dispose();
            pictImagen.Image = null;

            // pictPerfil.Image?.Dispose();
            // pictPerfil.Image = null;

            rutaFoto = "";

            errorProvider1.Clear();
        }

        private void MostrarFotoPerfil()
        {
            if (!string.IsNullOrWhiteSpace(rutaFoto)
        && System.IO.File.Exists(rutaFoto))
            {
                // Liberar las imágenes anteriores.
                pictImagen.Image?.Dispose();
                pictPerfil.Image?.Dispose();

                using (Image imagen = Image.FromFile(rutaFoto))
                {
                    pictImagen.Image = new Bitmap(imagen);
                    pictPerfil.Image = new Bitmap(imagen);
                }

                pictImagen.SizeMode = PictureBoxSizeMode.Zoom;
                pictPerfil.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void btnImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog seleccionar = new OpenFileDialog();

            seleccionar.Title = "Seleccionar fotografía de perfil";

            seleccionar.Filter =
                "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (seleccionar.ShowDialog() == DialogResult.OK)
            {
                rutaFoto = seleccionar.FileName;

                MostrarFotoPerfil();
            }
        }

        private void ActualizarResumenPerfil()
        {
            if (!controlador.ExistePerfil())
            {
                return;
            }

            PerfilProfesional perfil = controlador.ObtenerPerfil();

            lblPerfil.Text = perfil.TipoPerfil;

            lblHabilidades.Text =
                string.IsNullOrWhiteSpace(perfil.Habilidades)
                ? "Sin habilidades registradas"
                : perfil.Habilidades;

            if (!string.IsNullOrWhiteSpace(perfil.Empresa)
                || !string.IsNullOrWhiteSpace(perfil.Cargo))
            {
                lblExperiencia.Text =
                    "Empresa: " + perfil.Empresa +
                    Environment.NewLine +
                    "Cargo: " + perfil.Cargo;
            }
            else
            {
                lblExperiencia.Text = "Sin experiencia registrada";
            }

            // Formación académica
            if (controlador.ObtenerHistorial().Count > 0)
            {
                FormacionAcademica ultimaFormacion =
                    controlador.ObtenerHistorial()[
                        controlador.ObtenerHistorial().Count - 1];

                lblCarrera.Text = ultimaFormacion.Carrera;
                lblUniversidad.Text = ultimaFormacion.Institucion;
            }
            else
            {
                lblCarrera.Text = "Sin formación registrada";
                lblUniversidad.Text = "Sin universidad registrada";
            }

            rutaFoto = perfil.Foto;
            MostrarFotoPerfil();
        }

        private void pictPerfil_Click(object sender, EventArgs e)
        {

        }

        private void FrmGestionPerfilProfesional_Load(object sender, EventArgs e)
        {

        }
    }
}
