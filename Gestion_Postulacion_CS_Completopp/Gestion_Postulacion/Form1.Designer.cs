namespace Gestion_Postulacion
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            grpSistema = new GroupBox();
            btnSalir = new Button();
            btnCerrarSesion = new Button();
            grpNavegacion = new GroupBox();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            btnInicio = new Button();
            lblTituloModulo = new Label();
            tabPostular = new TabControl();
            tabPage1 = new TabPage();
            panelDatos = new Panel();
            btnLimpiar = new Button();
            btnPostular = new Button();
            btnAdjuntar = new Button();
            txtCurriculum = new TextBox();
            label6 = new Label();
            cmbTipoPerfil = new ComboBox();
            label5 = new Label();
            textBox3 = new TextBox();
            label4 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            cmbVacante = new ComboBox();
            label1 = new Label();
            lblSubtituloDatos = new Label();
            panel2 = new Panel();
            lblValPostulante = new Label();
            lblValFechaLimite = new Label();
            lblValEstado = new Label();
            lblValEmpresa = new Label();
            lblValVacante = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            tabPage2 = new TabPage();
            dgvHistorial = new DataGridView();
            cmbFiltroEstado = new ComboBox();
            lblFiltroEstado = new Label();
            txtBuscarHistorial = new TextBox();
            lblBuscarHistorial = new Label();
            lblTituloHistorial = new Label();
            tabPage3 = new TabPage();
            btnVerCV = new Button();
            btnActualizarEstado = new Button();
            txtObservacionEmpresa = new TextBox();
            lblObservacionEmpresa = new Label();
            cmbNuevoEstado = new ComboBox();
            lblNuevoEstado = new Label();
            txtCandidatoSeleccionado = new TextBox();
            lblCandidatoSel = new Label();
            dgvEmpresa = new DataGridView();
            lblTituloEmpresa = new Label();
            errorProvider1 = new ErrorProvider(components);
            panel1.SuspendLayout();
            grpSistema.SuspendLayout();
            grpNavegacion.SuspendLayout();
            tabPostular.SuspendLayout();
            tabPage1.SuspendLayout();
            panelDatos.SuspendLayout();
            panel2.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmpresa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(14, 107, 119);
            panel1.Controls.Add(grpSistema);
            panel1.Controls.Add(grpNavegacion);
            panel1.Controls.Add(btnInicio);
            panel1.Controls.Add(lblTituloModulo);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(210, 560);
            panel1.TabIndex = 0;
            // 
            // lblTituloModulo
            // 
            lblTituloModulo.AutoSize = true;
            lblTituloModulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTituloModulo.ForeColor = Color.White;
            lblTituloModulo.Location = new Point(18, 22);
            lblTituloModulo.Name = "lblTituloModulo";
            lblTituloModulo.Size = new Size(141, 25);
            lblTituloModulo.TabIndex = 0;
            lblTituloModulo.Text = "Postulaciones";
            // 
            // btnInicio
            // 
            btnInicio.BackColor = Color.FromArgb(20, 126, 140);
            btnInicio.FlatAppearance.BorderColor = Color.FromArgb(95, 175, 185);
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.Font = new Font("Segoe UI", 9.5F);
            btnInicio.ForeColor = Color.White;
            btnInicio.Location = new Point(20, 72);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(168, 36);
            btnInicio.TabIndex = 1;
            btnInicio.Text = "Inicio";
            btnInicio.TextAlign = ContentAlignment.MiddleLeft;
            btnInicio.UseVisualStyleBackColor = false;
            btnInicio.Click += btnInicio_Click;
            // 
            // grpNavegacion
            // 
            grpNavegacion.Controls.Add(button3);
            grpNavegacion.Controls.Add(button2);
            grpNavegacion.Controls.Add(button1);
            grpNavegacion.Font = new Font("Segoe UI", 9F);
            grpNavegacion.ForeColor = Color.White;
            grpNavegacion.Location = new Point(14, 125);
            grpNavegacion.Name = "grpNavegacion";
            grpNavegacion.Size = new Size(180, 185);
            grpNavegacion.TabIndex = 2;
            grpNavegacion.TabStop = false;
            grpNavegacion.Text = "Navegación";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(26, 145, 160);
            button1.FlatAppearance.BorderColor = Color.FromArgb(130, 200, 210);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(10, 26);
            button1.Name = "button1";
            button1.Size = new Size(160, 36);
            button1.TabIndex = 0;
            button1.Text = "Registrar Postulación";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(20, 126, 140);
            button2.FlatAppearance.BorderColor = Color.FromArgb(95, 175, 185);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9.5F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(10, 74);
            button2.Name = "button2";
            button2.Size = new Size(160, 36);
            button2.TabIndex = 1;
            button2.Text = "Historial";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(20, 126, 140);
            button3.FlatAppearance.BorderColor = Color.FromArgb(95, 175, 185);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 9.5F);
            button3.ForeColor = Color.White;
            button3.Location = new Point(10, 122);
            button3.Name = "button3";
            button3.Size = new Size(160, 36);
            button3.TabIndex = 2;
            button3.Text = "Revisión Empresa";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // grpSistema
            // 
            grpSistema.Controls.Add(btnSalir);
            grpSistema.Controls.Add(btnCerrarSesion);
            grpSistema.Font = new Font("Segoe UI", 9F);
            grpSistema.ForeColor = Color.White;
            grpSistema.Location = new Point(14, 405);
            grpSistema.Name = "grpSistema";
            grpSistema.Size = new Size(180, 130);
            grpSistema.TabIndex = 3;
            grpSistema.TabStop = false;
            grpSistema.Text = "Sistema";
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.BackColor = Color.FromArgb(20, 126, 140);
            btnCerrarSesion.FlatAppearance.BorderColor = Color.FromArgb(95, 175, 185);
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.Font = new Font("Segoe UI", 9.5F);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Location = new Point(10, 26);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(160, 35);
            btnCerrarSesion.TabIndex = 0;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.TextAlign = ContentAlignment.MiddleLeft;
            btnCerrarSesion.UseVisualStyleBackColor = false;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.FromArgb(20, 126, 140);
            btnSalir.FlatAppearance.BorderColor = Color.FromArgb(95, 175, 185);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 9.5F);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(10, 74);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(160, 35);
            btnSalir.TabIndex = 1;
            btnSalir.Text = "Salir";
            btnSalir.TextAlign = ContentAlignment.MiddleLeft;
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // tabPostular
            // 
            tabPostular.Controls.Add(tabPage1);
            tabPostular.Controls.Add(tabPage2);
            tabPostular.Controls.Add(tabPage3);
            tabPostular.Font = new Font("Segoe UI", 9.5F);
            tabPostular.Location = new Point(222, 12);
            tabPostular.Name = "tabPostular";
            tabPostular.SelectedIndex = 0;
            tabPostular.Size = new Size(766, 536);
            tabPostular.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(245, 247, 249);
            tabPage1.Controls.Add(panel2);
            tabPage1.Controls.Add(panelDatos);
            tabPage1.Location = new Point(4, 25);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(758, 507);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Datos de la Postulación";
            // 
            // panelDatos
            // 
            panelDatos.BackColor = Color.White;
            panelDatos.Controls.Add(btnLimpiar);
            panelDatos.Controls.Add(btnPostular);
            panelDatos.Controls.Add(btnAdjuntar);
            panelDatos.Controls.Add(txtCurriculum);
            panelDatos.Controls.Add(label6);
            panelDatos.Controls.Add(cmbTipoPerfil);
            panelDatos.Controls.Add(label5);
            panelDatos.Controls.Add(textBox3);
            panelDatos.Controls.Add(label4);
            panelDatos.Controls.Add(textBox2);
            panelDatos.Controls.Add(label3);
            panelDatos.Controls.Add(textBox1);
            panelDatos.Controls.Add(label2);
            panelDatos.Controls.Add(cmbVacante);
            panelDatos.Controls.Add(label1);
            panelDatos.Controls.Add(lblSubtituloDatos);
            panelDatos.Location = new Point(14, 14);
            panelDatos.Name = "panelDatos";
            panelDatos.Size = new Size(455, 480);
            panelDatos.TabIndex = 0;
            // 
            // lblSubtituloDatos
            // 
            lblSubtituloDatos.AutoSize = true;
            lblSubtituloDatos.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSubtituloDatos.ForeColor = Color.FromArgb(30, 30, 30);
            lblSubtituloDatos.Location = new Point(20, 18);
            lblSubtituloDatos.Name = "lblSubtituloDatos";
            lblSubtituloDatos.Size = new Size(216, 20);
            lblSubtituloDatos.TabIndex = 0;
            lblSubtituloDatos.Text = "Información de la Postulación";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(20, 54);
            label1.Name = "label1";
            label1.Size = new Size(118, 17);
            label1.TabIndex = 1;
            label1.Text = "Vacante Disponible:";
            // 
            // cmbVacante
            // 
            cmbVacante.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVacante.FormattingEnabled = true;
            cmbVacante.Location = new Point(20, 75);
            cmbVacante.Name = "cmbVacante";
            cmbVacante.Size = new Size(410, 24);
            cmbVacante.TabIndex = 2;
            cmbVacante.SelectedIndexChanged += cmbVacante_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(20, 112);
            label2.Name = "label2";
            label2.Size = new Size(73, 17);
            label2.TabIndex = 3;
            label2.Text = "Cédula / ID:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(20, 133);
            textBox1.MaxLength = 10;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(410, 24);
            textBox1.TabIndex = 4;
            textBox1.KeyPress += textBox1_KeyPress;
            textBox1.Validating += textBox1_Validating;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(20, 170);
            label3.Name = "label3";
            label3.Size = new Size(131, 17);
            label3.TabIndex = 5;
            label3.Text = "Nombres Completos:";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(20, 191);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(410, 24);
            textBox2.TabIndex = 6;
            textBox2.KeyPress += textBox2_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(20, 228);
            label4.Name = "label4";
            label4.Size = new Size(121, 17);
            label4.TabIndex = 7;
            label4.Text = "Correo Electrónico:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(20, 249);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(410, 24);
            textBox3.TabIndex = 8;
            textBox3.Validating += textBox3_Validating;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(20, 286);
            label5.Name = "label5";
            label5.Size = new Size(88, 17);
            label5.TabIndex = 9;
            label5.Text = "Tipo de Perfil:";
            // 
            // cmbTipoPerfil
            // 
            cmbTipoPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoPerfil.FormattingEnabled = true;
            cmbTipoPerfil.Location = new Point(20, 307);
            cmbTipoPerfil.Name = "cmbTipoPerfil";
            cmbTipoPerfil.Size = new Size(410, 24);
            cmbTipoPerfil.TabIndex = 10;
            cmbTipoPerfil.SelectedIndexChanged += cmbTipoPerfil_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(20, 344);
            label6.Name = "label6";
            label6.Size = new Size(101, 17);
            label6.TabIndex = 11;
            label6.Text = "Currículum (CV):";
            // 
            // txtCurriculum
            // 
            txtCurriculum.Location = new Point(20, 365);
            txtCurriculum.Name = "txtCurriculum";
            txtCurriculum.ReadOnly = true;
            txtCurriculum.Size = new Size(315, 24);
            txtCurriculum.TabIndex = 12;
            // 
            // btnAdjuntar
            // 
            btnAdjuntar.BackColor = Color.White;
            btnAdjuntar.Location = new Point(342, 364);
            btnAdjuntar.Name = "btnAdjuntar";
            btnAdjuntar.Size = new Size(88, 27);
            btnAdjuntar.TabIndex = 13;
            btnAdjuntar.Text = "Adjuntar...";
            btnAdjuntar.UseVisualStyleBackColor = false;
            btnAdjuntar.Click += btnAdjuntar_Click;
            // 
            // btnPostular
            // 
            btnPostular.BackColor = Color.White;
            btnPostular.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnPostular.Location = new Point(20, 420);
            btnPostular.Name = "btnPostular";
            btnPostular.Size = new Size(125, 36);
            btnPostular.TabIndex = 14;
            btnPostular.Text = "Postular";
            btnPostular.UseVisualStyleBackColor = false;
            btnPostular.Click += btnPostular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.White;
            btnLimpiar.Location = new Point(310, 420);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(120, 36);
            btnLimpiar.TabIndex = 15;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(lblValPostulante);
            panel2.Controls.Add(lblValFechaLimite);
            panel2.Controls.Add(lblValEstado);
            panel2.Controls.Add(lblValEmpresa);
            panel2.Controls.Add(lblValVacante);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Location = new Point(482, 14);
            panel2.Name = "panel2";
            panel2.Size = new Size(262, 480);
            panel2.TabIndex = 1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label12.ForeColor = Color.FromArgb(30, 30, 30);
            label12.Location = new Point(20, 18);
            label12.Name = "label12";
            label12.Size = new Size(161, 20);
            label12.TabIndex = 0;
            label12.Text = "Resumen de la Oferta";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(20, 56);
            label7.Name = "label7";
            label7.Size = new Size(55, 17);
            label7.TabIndex = 1;
            label7.Text = "Vacante:";
            // 
            // lblValVacante
            // 
            lblValVacante.AutoSize = true;
            lblValVacante.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValVacante.ForeColor = Color.FromArgb(14, 107, 119);
            lblValVacante.Location = new Point(20, 77);
            lblValVacante.MaximumSize = new Size(225, 0);
            lblValVacante.Name = "lblValVacante";
            lblValVacante.Size = new Size(21, 17);
            lblValVacante.TabIndex = 2;
            lblValVacante.Text = "—";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.DimGray;
            label8.Location = new Point(20, 116);
            label8.Name = "label8";
            label8.Size = new Size(59, 17);
            label8.TabIndex = 3;
            label8.Text = "Empresa:";
            // 
            // lblValEmpresa
            // 
            lblValEmpresa.AutoSize = true;
            lblValEmpresa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValEmpresa.ForeColor = Color.FromArgb(14, 107, 119);
            lblValEmpresa.Location = new Point(20, 137);
            lblValEmpresa.MaximumSize = new Size(225, 0);
            lblValEmpresa.Name = "lblValEmpresa";
            lblValEmpresa.Size = new Size(21, 17);
            lblValEmpresa.TabIndex = 4;
            lblValEmpresa.Text = "—";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.DimGray;
            label9.Location = new Point(20, 176);
            label9.Name = "label9";
            label9.Size = new Size(49, 17);
            label9.TabIndex = 5;
            label9.Text = "Estado:";
            // 
            // lblValEstado
            // 
            lblValEstado.AutoSize = true;
            lblValEstado.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValEstado.ForeColor = Color.FromArgb(14, 107, 119);
            lblValEstado.Location = new Point(20, 197);
            lblValEstado.Name = "lblValEstado";
            lblValEstado.Size = new Size(21, 17);
            lblValEstado.TabIndex = 6;
            lblValEstado.Text = "—";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.ForeColor = Color.DimGray;
            label10.Location = new Point(20, 236);
            label10.Name = "label10";
            label10.Size = new Size(81, 17);
            label10.TabIndex = 7;
            label10.Text = "Fecha Límite:";
            // 
            // lblValFechaLimite
            // 
            lblValFechaLimite.AutoSize = true;
            lblValFechaLimite.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValFechaLimite.ForeColor = Color.FromArgb(14, 107, 119);
            lblValFechaLimite.Location = new Point(20, 257);
            lblValFechaLimite.Name = "lblValFechaLimite";
            lblValFechaLimite.Size = new Size(21, 17);
            lblValFechaLimite.TabIndex = 8;
            lblValFechaLimite.Text = "—";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.DimGray;
            label11.Location = new Point(20, 296);
            label11.Name = "label11";
            label11.Size = new Size(71, 17);
            label11.TabIndex = 9;
            label11.Text = "Postulante:";
            // 
            // lblValPostulante
            // 
            lblValPostulante.AutoSize = true;
            lblValPostulante.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblValPostulante.ForeColor = Color.FromArgb(14, 107, 119);
            lblValPostulante.Location = new Point(20, 317);
            lblValPostulante.Name = "lblValPostulante";
            lblValPostulante.Size = new Size(71, 17);
            lblValPostulante.TabIndex = 10;
            lblValPostulante.Text = "Estudiante";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.White;
            tabPage2.Controls.Add(dgvHistorial);
            tabPage2.Controls.Add(cmbFiltroEstado);
            tabPage2.Controls.Add(lblFiltroEstado);
            tabPage2.Controls.Add(txtBuscarHistorial);
            tabPage2.Controls.Add(lblBuscarHistorial);
            tabPage2.Controls.Add(lblTituloHistorial);
            tabPage2.Location = new Point(4, 25);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(758, 507);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Historial de Postulaciones";
            // 
            // lblTituloHistorial
            // 
            lblTituloHistorial.AutoSize = true;
            lblTituloHistorial.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloHistorial.Location = new Point(20, 18);
            lblTituloHistorial.Name = "lblTituloHistorial";
            lblTituloHistorial.Size = new Size(276, 20);
            lblTituloHistorial.TabIndex = 0;
            lblTituloHistorial.Text = "Historial de Postulaciones Registradas";
            // 
            // lblBuscarHistorial
            // 
            lblBuscarHistorial.AutoSize = true;
            lblBuscarHistorial.Location = new Point(20, 56);
            lblBuscarHistorial.Name = "lblBuscarHistorial";
            lblBuscarHistorial.Size = new Size(49, 17);
            lblBuscarHistorial.TabIndex = 1;
            lblBuscarHistorial.Text = "Buscar:";
            // 
            // txtBuscarHistorial
            // 
            txtBuscarHistorial.Location = new Point(75, 53);
            txtBuscarHistorial.Name = "txtBuscarHistorial";
            txtBuscarHistorial.PlaceholderText = "Nombre, cédula o vacante...";
            txtBuscarHistorial.Size = new Size(280, 24);
            txtBuscarHistorial.TabIndex = 2;
            txtBuscarHistorial.TextChanged += txtBuscarHistorial_TextChanged;
            // 
            // lblFiltroEstado
            // 
            lblFiltroEstado.AutoSize = true;
            lblFiltroEstado.Location = new Point(380, 56);
            lblFiltroEstado.Name = "lblFiltroEstado";
            lblFiltroEstado.Size = new Size(49, 17);
            lblFiltroEstado.TabIndex = 3;
            lblFiltroEstado.Text = "Estado:";
            // 
            // cmbFiltroEstado
            // 
            cmbFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroEstado.FormattingEnabled = true;
            cmbFiltroEstado.Location = new Point(435, 53);
            cmbFiltroEstado.Name = "cmbFiltroEstado";
            cmbFiltroEstado.Size = new Size(180, 24);
            cmbFiltroEstado.TabIndex = 4;
            cmbFiltroEstado.SelectedIndexChanged += cmbFiltroEstado_SelectedIndexChanged;
            // 
            // dgvHistorial
            // 
            dgvHistorial.AllowUserToAddRows = false;
            dgvHistorial.AllowUserToDeleteRows = false;
            dgvHistorial.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistorial.BackgroundColor = Color.WhiteSmoke;
            dgvHistorial.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHistorial.Location = new Point(20, 92);
            dgvHistorial.Name = "dgvHistorial";
            dgvHistorial.ReadOnly = true;
            dgvHistorial.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorial.Size = new Size(718, 395);
            dgvHistorial.TabIndex = 5;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.White;
            tabPage3.Controls.Add(btnVerCV);
            tabPage3.Controls.Add(btnActualizarEstado);
            tabPage3.Controls.Add(txtObservacionEmpresa);
            tabPage3.Controls.Add(lblObservacionEmpresa);
            tabPage3.Controls.Add(cmbNuevoEstado);
            tabPage3.Controls.Add(lblNuevoEstado);
            tabPage3.Controls.Add(txtCandidatoSeleccionado);
            tabPage3.Controls.Add(lblCandidatoSel);
            tabPage3.Controls.Add(dgvEmpresa);
            tabPage3.Controls.Add(lblTituloEmpresa);
            tabPage3.Location = new Point(4, 25);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(758, 507);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Revisión de Candidatos";
            // 
            // lblTituloEmpresa
            // 
            lblTituloEmpresa.AutoSize = true;
            lblTituloEmpresa.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTituloEmpresa.Location = new Point(20, 18);
            lblTituloEmpresa.Name = "lblTituloEmpresa";
            lblTituloEmpresa.Size = new Size(343, 20);
            lblTituloEmpresa.TabIndex = 0;
            lblTituloEmpresa.Text = "Panel de Empresa — Revisión y Cambio de Estado";
            // 
            // dgvEmpresa
            // 
            dgvEmpresa.AllowUserToAddRows = false;
            dgvEmpresa.AllowUserToDeleteRows = false;
            dgvEmpresa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmpresa.BackgroundColor = Color.WhiteSmoke;
            dgvEmpresa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmpresa.Location = new Point(20, 50);
            dgvEmpresa.Name = "dgvEmpresa";
            dgvEmpresa.ReadOnly = true;
            dgvEmpresa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmpresa.Size = new Size(718, 270);
            dgvEmpresa.TabIndex = 1;
            dgvEmpresa.SelectionChanged += dgvEmpresa_SelectionChanged;
            // 
            // lblCandidatoSel
            // 
            lblCandidatoSel.AutoSize = true;
            lblCandidatoSel.Location = new Point(20, 338);
            lblCandidatoSel.Name = "lblCandidatoSel";
            lblCandidatoSel.Size = new Size(150, 17);
            lblCandidatoSel.TabIndex = 2;
            lblCandidatoSel.Text = "Candidato Seleccionado:";
            // 
            // txtCandidatoSeleccionado
            // 
            txtCandidatoSeleccionado.Location = new Point(176, 335);
            txtCandidatoSeleccionado.Name = "txtCandidatoSeleccionado";
            txtCandidatoSeleccionado.ReadOnly = true;
            txtCandidatoSeleccionado.Size = new Size(270, 24);
            txtCandidatoSeleccionado.TabIndex = 3;
            // 
            // lblNuevoEstado
            // 
            lblNuevoEstado.AutoSize = true;
            lblNuevoEstado.Location = new Point(462, 338);
            lblNuevoEstado.Name = "lblNuevoEstado";
            lblNuevoEstado.Size = new Size(92, 17);
            lblNuevoEstado.TabIndex = 4;
            lblNuevoEstado.Text = "Nuevo Estado:";
            // 
            // cmbNuevoEstado
            // 
            cmbNuevoEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNuevoEstado.FormattingEnabled = true;
            cmbNuevoEstado.Location = new Point(560, 335);
            cmbNuevoEstado.Name = "cmbNuevoEstado";
            cmbNuevoEstado.Size = new Size(178, 24);
            cmbNuevoEstado.TabIndex = 5;
            // 
            // lblObservacionEmpresa
            // 
            lblObservacionEmpresa.AutoSize = true;
            lblObservacionEmpresa.Location = new Point(20, 380);
            lblObservacionEmpresa.Name = "lblObservacionEmpresa";
            lblObservacionEmpresa.Size = new Size(138, 17);
            lblObservacionEmpresa.TabIndex = 6;
            lblObservacionEmpresa.Text = "Observación Empresa:";
            // 
            // txtObservacionEmpresa
            // 
            txtObservacionEmpresa.Location = new Point(176, 377);
            txtObservacionEmpresa.Name = "txtObservacionEmpresa";
            txtObservacionEmpresa.Size = new Size(562, 24);
            txtObservacionEmpresa.TabIndex = 7;
            // 
            // btnActualizarEstado
            // 
            btnActualizarEstado.BackColor = Color.White;
            btnActualizarEstado.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnActualizarEstado.Location = new Point(20, 435);
            btnActualizarEstado.Name = "btnActualizarEstado";
            btnActualizarEstado.Size = new Size(165, 36);
            btnActualizarEstado.TabIndex = 8;
            btnActualizarEstado.Text = "Actualizar Estado";
            btnActualizarEstado.UseVisualStyleBackColor = false;
            btnActualizarEstado.Click += btnActualizarEstado_Click;
            // 
            // btnVerCV
            // 
            btnVerCV.BackColor = Color.White;
            btnVerCV.Location = new Point(200, 435);
            btnVerCV.Name = "btnVerCV";
            btnVerCV.Size = new Size(165, 36);
            btnVerCV.TabIndex = 9;
            btnVerCV.Text = "Ver Currículum";
            btnVerCV.UseVisualStyleBackColor = false;
            btnVerCV.Click += btnVerCV_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 242, 245);
            ClientSize = new Size(1000, 560);
            Controls.Add(tabPostular);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProyectoGrupo4 - Gestión de Postulaciones";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            grpSistema.ResumeLayout(false);
            grpNavegacion.ResumeLayout(false);
            tabPostular.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            panelDatos.ResumeLayout(false);
            panelDatos.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistorial).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmpresa).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblTituloModulo;
        private Button btnInicio;
        private GroupBox grpNavegacion;
        private Button button1;
        private Button button2;
        private Button button3;
        private GroupBox grpSistema;
        private Button btnCerrarSesion;
        private Button btnSalir;
        private TabControl tabPostular;
        private TabPage tabPage1;
        private Panel panelDatos;
        private Label lblSubtituloDatos;
        private Label label1;
        private ComboBox cmbVacante;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
        private TextBox textBox2;
        private Label label4;
        private TextBox textBox3;
        private Label label5;
        private ComboBox cmbTipoPerfil;
        private Label label6;
        private TextBox txtCurriculum;
        private Button btnAdjuntar;
        private Button btnPostular;
        private Button btnLimpiar;
        private Panel panel2;
        private Label label12;
        private Label label7;
        private Label lblValVacante;
        private Label label8;
        private Label lblValEmpresa;
        private Label label9;
        private Label lblValEstado;
        private Label label10;
        private Label lblValFechaLimite;
        private Label label11;
        private Label lblValPostulante;
        private TabPage tabPage2;
        private Label lblTituloHistorial;
        private Label lblBuscarHistorial;
        private TextBox txtBuscarHistorial;
        private Label lblFiltroEstado;
        private ComboBox cmbFiltroEstado;
        private DataGridView dgvHistorial;
        private TabPage tabPage3;
        private Label lblTituloEmpresa;
        private DataGridView dgvEmpresa;
        private Label lblCandidatoSel;
        private TextBox txtCandidatoSeleccionado;
        private Label lblNuevoEstado;
        private ComboBox cmbNuevoEstado;
        private Label lblObservacionEmpresa;
        private TextBox txtObservacionEmpresa;
        private Button btnActualizarEstado;
        private Button btnVerCV;
        private ErrorProvider errorProvider1;
    }
}
