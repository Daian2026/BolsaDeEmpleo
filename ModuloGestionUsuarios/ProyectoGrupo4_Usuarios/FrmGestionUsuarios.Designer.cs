namespace ProyectoGrupo4
{
    partial class FrmGestionUsuarios
    {
        private System.ComponentModel.IContainer components = null;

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
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblSidebarTitulo = new System.Windows.Forms.Label();
            this.btnNavInicio = new System.Windows.Forms.Button();
            this.pnlNavGroup = new System.Windows.Forms.Panel();
            this.btnNavUsuarios = new System.Windows.Forms.Button();
            this.btnNavRoles = new System.Windows.Forms.Button();
            this.btnNavPermisos = new System.Windows.Forms.Button();
            this.btnNavAuditoria = new System.Windows.Forms.Button();
            this.btnNavConfig = new System.Windows.Forms.Button();
            this.pnlBottomGroup = new System.Windows.Forms.Panel();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.tabControlUsuarios = new System.Windows.Forms.TabControl();
            this.tabDatosUsuario = new System.Windows.Forms.TabPage();
            this.lblSeccionTitulo = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblNombreCompleto = new System.Windows.Forms.Label();
            this.txtNombreCompleto = new System.Windows.Forms.TextBox();
            this.lblNivelAcceso = new System.Windows.Forms.Label();
            this.nudNivelAcceso = new System.Windows.Forms.NumericUpDown();
            this.lblRol = new System.Windows.Forms.Label();
            this.cboRol = new System.Windows.Forms.ComboBox();
            this.chkCuentaTemporal = new System.Windows.Forms.CheckBox();
            this.lblVencimiento = new System.Windows.Forms.Label();
            this.dtpVencimiento = new System.Windows.Forms.DateTimePicker();
            this.lblResumenTitulo = new System.Windows.Forms.Label();
            this.lblResUsuario = new System.Windows.Forms.Label();
            this.lblResUsuarioVal = new System.Windows.Forms.Label();
            this.lblResNombre = new System.Windows.Forms.Label();
            this.lblResNombreVal = new System.Windows.Forms.Label();
            this.lblResNivel = new System.Windows.Forms.Label();
            this.lblResNivelVal = new System.Windows.Forms.Label();
            this.lblResRol = new System.Windows.Forms.Label();
            this.lblResRolVal = new System.Windows.Forms.Label();
            this.lblResTipoCuenta = new System.Windows.Forms.Label();
            this.lblResTipoCuentaVal = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.tabPermisos = new System.Windows.Forms.TabPage();
            this.lblPermisosInfo = new System.Windows.Forms.Label();
            this.tabAuditoria = new System.Windows.Forms.TabPage();
            this.lblAuditoriaInfo = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlSidebar.SuspendLayout();
            this.pnlNavGroup.SuspendLayout();
            this.pnlBottomGroup.SuspendLayout();
            this.tabControlUsuarios.SuspendLayout();
            this.tabDatosUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivelAcceso)).BeginInit();
            this.tabPermisos.SuspendLayout();
            this.tabAuditoria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.pnlSidebar.Controls.Add(this.pnlBottomGroup);
            this.pnlSidebar.Controls.Add(this.pnlNavGroup);
            this.pnlSidebar.Controls.Add(this.btnNavInicio);
            this.pnlSidebar.Controls.Add(this.lblSidebarTitulo);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(175, 450);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblSidebarTitulo
            // 
            this.lblSidebarTitulo.AutoSize = true;
            this.lblSidebarTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSidebarTitulo.ForeColor = System.Drawing.Color.White;
            this.lblSidebarTitulo.Location = new System.Drawing.Point(16, 16);
            this.lblSidebarTitulo.Name = "lblSidebarTitulo";
            this.lblSidebarTitulo.Size = new System.Drawing.Size(77, 21);
            this.lblSidebarTitulo.TabIndex = 0;
            this.lblSidebarTitulo.Text = "Usuarios";
            // 
            // btnNavInicio
            // 
            this.btnNavInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnNavInicio.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnNavInicio.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavInicio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNavInicio.ForeColor = System.Drawing.Color.White;
            this.btnNavInicio.Location = new System.Drawing.Point(22, 68);
            this.btnNavInicio.Name = "btnNavInicio";
            this.btnNavInicio.Size = new System.Drawing.Size(128, 28);
            this.btnNavInicio.TabIndex = 1;
            this.btnNavInicio.Text = "Inicio";
            this.btnNavInicio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavInicio.UseVisualStyleBackColor = false;
            // 
            // pnlNavGroup
            // 
            this.pnlNavGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlNavGroup.Controls.Add(this.btnNavConfig);
            this.pnlNavGroup.Controls.Add(this.btnNavAuditoria);
            this.pnlNavGroup.Controls.Add(this.btnNavPermisos);
            this.pnlNavGroup.Controls.Add(this.btnNavRoles);
            this.pnlNavGroup.Controls.Add(this.btnNavUsuarios);
            this.pnlNavGroup.Location = new System.Drawing.Point(16, 114);
            this.pnlNavGroup.Name = "pnlNavGroup";
            this.pnlNavGroup.Size = new System.Drawing.Size(142, 186);
            this.pnlNavGroup.TabIndex = 2;
            // 
            // btnNavUsuarios
            // 
            this.btnNavUsuarios.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(142)))), ((int)(((byte)(158)))));
            this.btnNavUsuarios.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(200)))), ((int)(((byte)(208)))));
            this.btnNavUsuarios.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUsuarios.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNavUsuarios.ForeColor = System.Drawing.Color.White;
            this.btnNavUsuarios.Location = new System.Drawing.Point(6, 8);
            this.btnNavUsuarios.Name = "btnNavUsuarios";
            this.btnNavUsuarios.Size = new System.Drawing.Size(128, 28);
            this.btnNavUsuarios.TabIndex = 0;
            this.btnNavUsuarios.Text = "Gestión Usuarios";
            this.btnNavUsuarios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavUsuarios.UseVisualStyleBackColor = false;
            // 
            // btnNavRoles
            // 
            this.btnNavRoles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnNavRoles.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnNavRoles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRoles.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNavRoles.ForeColor = System.Drawing.Color.White;
            this.btnNavRoles.Location = new System.Drawing.Point(6, 42);
            this.btnNavRoles.Name = "btnNavRoles";
            this.btnNavRoles.Size = new System.Drawing.Size(128, 28);
            this.btnNavRoles.TabIndex = 1;
            this.btnNavRoles.Text = "Roles";
            this.btnNavRoles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRoles.UseVisualStyleBackColor = false;
            // 
            // btnNavPermisos
            // 
            this.btnNavPermisos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnNavPermisos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnNavPermisos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavPermisos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNavPermisos.ForeColor = System.Drawing.Color.White;
            this.btnNavPermisos.Location = new System.Drawing.Point(6, 76);
            this.btnNavPermisos.Name = "btnNavPermisos";
            this.btnNavPermisos.Size = new System.Drawing.Size(128, 28);
            this.btnNavPermisos.TabIndex = 2;
            this.btnNavPermisos.Text = "Permisos";
            this.btnNavPermisos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavPermisos.UseVisualStyleBackColor = false;
            // 
            // btnNavAuditoria
            // 
            this.btnNavAuditoria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnNavAuditoria.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnNavAuditoria.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAuditoria.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNavAuditoria.ForeColor = System.Drawing.Color.White;
            this.btnNavAuditoria.Location = new System.Drawing.Point(6, 110);
            this.btnNavAuditoria.Name = "btnNavAuditoria";
            this.btnNavAuditoria.Size = new System.Drawing.Size(128, 28);
            this.btnNavAuditoria.TabIndex = 3;
            this.btnNavAuditoria.Text = "Auditoría";
            this.btnNavAuditoria.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavAuditoria.UseVisualStyleBackColor = false;
            // 
            // btnNavConfig
            // 
            this.btnNavConfig.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnNavConfig.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnNavConfig.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavConfig.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNavConfig.ForeColor = System.Drawing.Color.White;
            this.btnNavConfig.Location = new System.Drawing.Point(6, 144);
            this.btnNavConfig.Name = "btnNavConfig";
            this.btnNavConfig.Size = new System.Drawing.Size(128, 28);
            this.btnNavConfig.TabIndex = 4;
            this.btnNavConfig.Text = "Configuración";
            this.btnNavConfig.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavConfig.UseVisualStyleBackColor = false;
            // 
            // pnlBottomGroup
            // 
            this.pnlBottomGroup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBottomGroup.Controls.Add(this.btnSalir);
            this.pnlBottomGroup.Controls.Add(this.btnCerrarSesion);
            this.pnlBottomGroup.Location = new System.Drawing.Point(16, 326);
            this.pnlBottomGroup.Name = "pnlBottomGroup";
            this.pnlBottomGroup.Size = new System.Drawing.Size(142, 76);
            this.pnlBottomGroup.TabIndex = 3;
            // 
            // btnCerrarSesion
            // 
            this.btnCerrarSesion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnCerrarSesion.CausesValidation = false;
            this.btnCerrarSesion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnCerrarSesion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCerrarSesion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCerrarSesion.ForeColor = System.Drawing.Color.White;
            this.btnCerrarSesion.Location = new System.Drawing.Point(6, 7);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(128, 28);
            this.btnCerrarSesion.TabIndex = 0;
            this.btnCerrarSesion.Text = "Cerrar Sesión";
            this.btnCerrarSesion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCerrarSesion.UseVisualStyleBackColor = false;
            this.btnCerrarSesion.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnSalir.CausesValidation = false;
            this.btnSalir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(6, 40);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(128, 28);
            this.btnSalir.TabIndex = 1;
            this.btnSalir.Text = "Salir";
            this.btnSalir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // tabControlUsuarios
            // 
            this.tabControlUsuarios.Controls.Add(this.tabDatosUsuario);
            this.tabControlUsuarios.Controls.Add(this.tabPermisos);
            this.tabControlUsuarios.Controls.Add(this.tabAuditoria);
            this.tabControlUsuarios.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlUsuarios.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControlUsuarios.Location = new System.Drawing.Point(175, 0);
            this.tabControlUsuarios.Name = "tabControlUsuarios";
            this.tabControlUsuarios.SelectedIndex = 0;
            this.tabControlUsuarios.Size = new System.Drawing.Size(645, 450);
            this.tabControlUsuarios.TabIndex = 1;
            // 
            // tabDatosUsuario
            // 
            this.tabDatosUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.tabDatosUsuario.Controls.Add(this.btnLimpiar);
            this.tabDatosUsuario.Controls.Add(this.btnEditar);
            this.tabDatosUsuario.Controls.Add(this.btnGuardar);
            this.tabDatosUsuario.Controls.Add(this.lblResTipoCuentaVal);
            this.tabDatosUsuario.Controls.Add(this.lblResTipoCuenta);
            this.tabDatosUsuario.Controls.Add(this.lblResRolVal);
            this.tabDatosUsuario.Controls.Add(this.lblResRol);
            this.tabDatosUsuario.Controls.Add(this.lblResNivelVal);
            this.tabDatosUsuario.Controls.Add(this.lblResNivel);
            this.tabDatosUsuario.Controls.Add(this.lblResNombreVal);
            this.tabDatosUsuario.Controls.Add(this.lblResNombre);
            this.tabDatosUsuario.Controls.Add(this.lblResUsuarioVal);
            this.tabDatosUsuario.Controls.Add(this.lblResUsuario);
            this.tabDatosUsuario.Controls.Add(this.lblResumenTitulo);
            this.tabDatosUsuario.Controls.Add(this.dtpVencimiento);
            this.tabDatosUsuario.Controls.Add(this.lblVencimiento);
            this.tabDatosUsuario.Controls.Add(this.chkCuentaTemporal);
            this.tabDatosUsuario.Controls.Add(this.cboRol);
            this.tabDatosUsuario.Controls.Add(this.lblRol);
            this.tabDatosUsuario.Controls.Add(this.nudNivelAcceso);
            this.tabDatosUsuario.Controls.Add(this.lblNivelAcceso);
            this.tabDatosUsuario.Controls.Add(this.txtNombreCompleto);
            this.tabDatosUsuario.Controls.Add(this.lblNombreCompleto);
            this.tabDatosUsuario.Controls.Add(this.txtUsuario);
            this.tabDatosUsuario.Controls.Add(this.lblUsuario);
            this.tabDatosUsuario.Controls.Add(this.lblSeccionTitulo);
            this.tabDatosUsuario.Location = new System.Drawing.Point(4, 24);
            this.tabDatosUsuario.Name = "tabDatosUsuario";
            this.tabDatosUsuario.Padding = new System.Windows.Forms.Padding(3);
            this.tabDatosUsuario.Size = new System.Drawing.Size(637, 422);
            this.tabDatosUsuario.TabIndex = 0;
            this.tabDatosUsuario.Text = "Datos del Usuario";
            // 
            // lblSeccionTitulo
            // 
            this.lblSeccionTitulo.AutoSize = true;
            this.lblSeccionTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSeccionTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblSeccionTitulo.Location = new System.Drawing.Point(18, 16);
            this.lblSeccionTitulo.Name = "lblSeccionTitulo";
            this.lblSeccionTitulo.Size = new System.Drawing.Size(173, 19);
            this.lblSeccionTitulo.TabIndex = 0;
            this.lblSeccionTitulo.Text = "Información del Usuario";
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblUsuario.Location = new System.Drawing.Point(18, 54);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(52, 15);
            this.lblUsuario.TabIndex = 1;
            this.lblUsuario.Text = "Usuario:";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Location = new System.Drawing.Point(150, 51);
            this.txtUsuario.MaxLength = 25;
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(205, 23);
            this.txtUsuario.TabIndex = 2;
            this.txtUsuario.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtUsuario_KeyPress);
            this.txtUsuario.TextChanged += new System.EventHandler(this.txtUsuario_TextChanged);
            this.txtUsuario.Validating += new System.ComponentModel.CancelEventHandler(this.txtUsuario_Validating);
            // 
            // lblNombreCompleto
            // 
            this.lblNombreCompleto.AutoSize = true;
            this.lblNombreCompleto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblNombreCompleto.Location = new System.Drawing.Point(18, 92);
            this.lblNombreCompleto.Name = "lblNombreCompleto";
            this.lblNombreCompleto.Size = new System.Drawing.Size(108, 15);
            this.lblNombreCompleto.TabIndex = 3;
            this.lblNombreCompleto.Text = "Nombre Completo:";
            // 
            // txtNombreCompleto
            // 
            this.txtNombreCompleto.Location = new System.Drawing.Point(150, 89);
            this.txtNombreCompleto.MaxLength = 80;
            this.txtNombreCompleto.Name = "txtNombreCompleto";
            this.txtNombreCompleto.Size = new System.Drawing.Size(205, 23);
            this.txtNombreCompleto.TabIndex = 4;
            this.txtNombreCompleto.TextChanged += new System.EventHandler(this.Campos_TextOrDateChanged);
            this.txtNombreCompleto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNombreCompleto_KeyPress);
            // 
            // lblNivelAcceso
            // 
            this.lblNivelAcceso.AutoSize = true;
            this.lblNivelAcceso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblNivelAcceso.Location = new System.Drawing.Point(18, 130);
            this.lblNivelAcceso.Name = "lblNivelAcceso";
            this.lblNivelAcceso.Size = new System.Drawing.Size(101, 15);
            this.lblNivelAcceso.TabIndex = 5;
            this.lblNivelAcceso.Text = "Nivel de Acceso:";
            // 
            // nudNivelAcceso
            // 
            this.nudNivelAcceso.Location = new System.Drawing.Point(150, 127);
            this.nudNivelAcceso.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudNivelAcceso.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudNivelAcceso.Name = "nudNivelAcceso";
            this.nudNivelAcceso.Size = new System.Drawing.Size(205, 23);
            this.nudNivelAcceso.TabIndex = 6;
            this.nudNivelAcceso.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudNivelAcceso.ValueChanged += new System.EventHandler(this.nudNivelAcceso_ValueChanged);
            // 
            // lblRol
            // 
            this.lblRol.AutoSize = true;
            this.lblRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblRol.Location = new System.Drawing.Point(18, 168);
            this.lblRol.Name = "lblRol";
            this.lblRol.Size = new System.Drawing.Size(29, 15);
            this.lblRol.TabIndex = 7;
            this.lblRol.Text = "Rol:";
            // 
            // cboRol
            // 
            this.cboRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRol.FormattingEnabled = true;
            this.cboRol.Items.AddRange(new object[] {
            "Administrador",
            "Supervisor",
            "Cajero",
            "Operador"});
            this.cboRol.Location = new System.Drawing.Point(150, 165);
            this.cboRol.Name = "cboRol";
            this.cboRol.Size = new System.Drawing.Size(205, 23);
            this.cboRol.TabIndex = 8;
            this.cboRol.SelectedIndexChanged += new System.EventHandler(this.cboRol_SelectedIndexChanged);
            // 
            // chkCuentaTemporal
            // 
            this.chkCuentaTemporal.AutoSize = true;
            this.chkCuentaTemporal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.chkCuentaTemporal.Location = new System.Drawing.Point(150, 203);
            this.chkCuentaTemporal.Name = "chkCuentaTemporal";
            this.chkCuentaTemporal.Size = new System.Drawing.Size(119, 19);
            this.chkCuentaTemporal.TabIndex = 9;
            this.chkCuentaTemporal.Text = "Cuenta Temporal";
            this.chkCuentaTemporal.UseVisualStyleBackColor = true;
            this.chkCuentaTemporal.CheckedChanged += new System.EventHandler(this.chkCuentaTemporal_CheckedChanged);
            // 
            // lblVencimiento
            // 
            this.lblVencimiento.AutoSize = true;
            this.lblVencimiento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblVencimiento.Location = new System.Drawing.Point(18, 237);
            this.lblVencimiento.Name = "lblVencimiento";
            this.lblVencimiento.Size = new System.Drawing.Size(76, 15);
            this.lblVencimiento.TabIndex = 10;
            this.lblVencimiento.Text = "Vencimiento:";
            // 
            // dtpVencimiento
            // 
            this.dtpVencimiento.Enabled = false;
            this.dtpVencimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpVencimiento.Location = new System.Drawing.Point(150, 234);
            this.dtpVencimiento.Name = "dtpVencimiento";
            this.dtpVencimiento.Size = new System.Drawing.Size(205, 23);
            this.dtpVencimiento.TabIndex = 11;
            this.dtpVencimiento.ValueChanged += new System.EventHandler(this.Campos_TextOrDateChanged);
            // 
            // lblResumenTitulo
            // 
            this.lblResumenTitulo.AutoSize = true;
            this.lblResumenTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResumenTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblResumenTitulo.Location = new System.Drawing.Point(400, 16);
            this.lblResumenTitulo.Name = "lblResumenTitulo";
            this.lblResumenTitulo.Size = new System.Drawing.Size(156, 19);
            this.lblResumenTitulo.TabIndex = 12;
            this.lblResumenTitulo.Text = "Resumen del Usuario";
            // 
            // lblResUsuario
            // 
            this.lblResUsuario.AutoSize = true;
            this.lblResUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblResUsuario.Location = new System.Drawing.Point(400, 54);
            this.lblResUsuario.Name = "lblResUsuario";
            this.lblResUsuario.Size = new System.Drawing.Size(52, 15);
            this.lblResUsuario.TabIndex = 13;
            this.lblResUsuario.Text = "Usuario:";
            // 
            // lblResUsuarioVal
            // 
            this.lblResUsuarioVal.AutoSize = true;
            this.lblResUsuarioVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResUsuarioVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.lblResUsuarioVal.Location = new System.Drawing.Point(478, 54);
            this.lblResUsuarioVal.Name = "lblResUsuarioVal";
            this.lblResUsuarioVal.Size = new System.Drawing.Size(18, 15);
            this.lblResUsuarioVal.TabIndex = 14;
            this.lblResUsuarioVal.Text = "—";
            // 
            // lblResNombre
            // 
            this.lblResNombre.AutoSize = true;
            this.lblResNombre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblResNombre.Location = new System.Drawing.Point(400, 92);
            this.lblResNombre.Name = "lblResNombre";
            this.lblResNombre.Size = new System.Drawing.Size(52, 15);
            this.lblResNombre.TabIndex = 15;
            this.lblResNombre.Text = "Nombre:";
            // 
            // lblResNombreVal
            // 
            this.lblResNombreVal.AutoSize = true;
            this.lblResNombreVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResNombreVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.lblResNombreVal.Location = new System.Drawing.Point(478, 92);
            this.lblResNombreVal.Name = "lblResNombreVal";
            this.lblResNombreVal.Size = new System.Drawing.Size(18, 15);
            this.lblResNombreVal.TabIndex = 16;
            this.lblResNombreVal.Text = "—";
            // 
            // lblResNivel
            // 
            this.lblResNivel.AutoSize = true;
            this.lblResNivel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblResNivel.Location = new System.Drawing.Point(400, 130);
            this.lblResNivel.Name = "lblResNivel";
            this.lblResNivel.Size = new System.Drawing.Size(38, 15);
            this.lblResNivel.TabIndex = 17;
            this.lblResNivel.Text = "Nivel:";
            // 
            // lblResNivelVal
            // 
            this.lblResNivelVal.AutoSize = true;
            this.lblResNivelVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResNivelVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.lblResNivelVal.Location = new System.Drawing.Point(478, 130);
            this.lblResNivelVal.Name = "lblResNivelVal";
            this.lblResNivelVal.Size = new System.Drawing.Size(14, 15);
            this.lblResNivelVal.TabIndex = 18;
            this.lblResNivelVal.Text = "1";
            // 
            // lblResRol
            // 
            this.lblResRol.AutoSize = true;
            this.lblResRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblResRol.Location = new System.Drawing.Point(400, 168);
            this.lblResRol.Name = "lblResRol";
            this.lblResRol.Size = new System.Drawing.Size(29, 15);
            this.lblResRol.TabIndex = 19;
            this.lblResRol.Text = "Rol:";
            // 
            // lblResRolVal
            // 
            this.lblResRolVal.AutoSize = true;
            this.lblResRolVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResRolVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.lblResRolVal.Location = new System.Drawing.Point(478, 168);
            this.lblResRolVal.Name = "lblResRolVal";
            this.lblResRolVal.Size = new System.Drawing.Size(18, 15);
            this.lblResRolVal.TabIndex = 20;
            this.lblResRolVal.Text = "—";
            // 
            // lblResTipoCuenta
            // 
            this.lblResTipoCuenta.AutoSize = true;
            this.lblResTipoCuenta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblResTipoCuenta.Location = new System.Drawing.Point(400, 206);
            this.lblResTipoCuenta.Name = "lblResTipoCuenta";
            this.lblResTipoCuenta.Size = new System.Drawing.Size(49, 15);
            this.lblResTipoCuenta.TabIndex = 21;
            this.lblResTipoCuenta.Text = "Cuenta:";
            // 
            // lblResTipoCuentaVal
            // 
            this.lblResTipoCuentaVal.AutoSize = true;
            this.lblResTipoCuentaVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResTipoCuentaVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.lblResTipoCuentaVal.Location = new System.Drawing.Point(478, 206);
            this.lblResTipoCuentaVal.Name = "lblResTipoCuentaVal";
            this.lblResTipoCuentaVal.Size = new System.Drawing.Size(72, 15);
            this.lblResTipoCuentaVal.TabIndex = 22;
            this.lblResTipoCuentaVal.Text = "Permanente";
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.White;
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Location = new System.Drawing.Point(18, 355);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(90, 28);
            this.btnGuardar.TabIndex = 23;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.Color.White;
            this.btnEditar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditar.Location = new System.Drawing.Point(120, 355);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(90, 28);
            this.btnEditar.TabIndex = 24;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.White;
            this.btnLimpiar.CausesValidation = false;
            this.btnLimpiar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Location = new System.Drawing.Point(515, 355);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(90, 28);
            this.btnLimpiar.TabIndex = 25;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // tabPermisos
            // 
            this.tabPermisos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.tabPermisos.Controls.Add(this.lblPermisosInfo);
            this.tabPermisos.Location = new System.Drawing.Point(4, 24);
            this.tabPermisos.Name = "tabPermisos";
            this.tabPermisos.Padding = new System.Windows.Forms.Padding(3);
            this.tabPermisos.Size = new System.Drawing.Size(637, 422);
            this.tabPermisos.TabIndex = 1;
            this.tabPermisos.Text = "Permisos y Roles";
            // 
            // lblPermisosInfo
            // 
            this.lblPermisosInfo.AutoSize = true;
            this.lblPermisosInfo.Location = new System.Drawing.Point(20, 22);
            this.lblPermisosInfo.Name = "lblPermisosInfo";
            this.lblPermisosInfo.Size = new System.Drawing.Size(219, 15);
            this.lblPermisosInfo.TabIndex = 0;
            this.lblPermisosInfo.Text = "Configuración de permisos por nivel de acceso.";
            // 
            // tabAuditoria
            // 
            this.tabAuditoria.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.tabAuditoria.Controls.Add(this.lblAuditoriaInfo);
            this.tabAuditoria.Location = new System.Drawing.Point(4, 24);
            this.tabAuditoria.Name = "tabAuditoria";
            this.tabAuditoria.Padding = new System.Windows.Forms.Padding(3);
            this.tabAuditoria.Size = new System.Drawing.Size(637, 422);
            this.tabAuditoria.TabIndex = 2;
            this.tabAuditoria.Text = "Auditoría";
            // 
            // lblAuditoriaInfo
            // 
            this.lblAuditoriaInfo.AutoSize = true;
            this.lblAuditoriaInfo.Location = new System.Drawing.Point(20, 22);
            this.lblAuditoriaInfo.Name = "lblAuditoriaInfo";
            this.lblAuditoriaInfo.Size = new System.Drawing.Size(201, 15);
            this.lblAuditoriaInfo.TabIndex = 0;
            this.lblAuditoriaInfo.Text = "Registro de actividad y cuentas temporales.";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmGestionUsuarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 450);
            this.Controls.Add(this.tabControlUsuarios);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmGestionUsuarios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Usuarios - Validaciones";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlNavGroup.ResumeLayout(false);
            this.pnlBottomGroup.ResumeLayout(false);
            this.tabControlUsuarios.ResumeLayout(false);
            this.tabDatosUsuario.ResumeLayout(false);
            this.tabDatosUsuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNivelAcceso)).EndInit();
            this.tabPermisos.ResumeLayout(false);
            this.tabPermisos.PerformLayout();
            this.tabAuditoria.ResumeLayout(false);
            this.tabAuditoria.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblSidebarTitulo;
        private System.Windows.Forms.Button btnNavInicio;
        private System.Windows.Forms.Panel pnlNavGroup;
        private System.Windows.Forms.Button btnNavUsuarios;
        private System.Windows.Forms.Button btnNavRoles;
        private System.Windows.Forms.Button btnNavPermisos;
        private System.Windows.Forms.Button btnNavAuditoria;
        private System.Windows.Forms.Button btnNavConfig;
        private System.Windows.Forms.Panel pnlBottomGroup;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.TabControl tabControlUsuarios;
        private System.Windows.Forms.TabPage tabDatosUsuario;
        private System.Windows.Forms.Label lblSeccionTitulo;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblNombreCompleto;
        private System.Windows.Forms.TextBox txtNombreCompleto;
        private System.Windows.Forms.Label lblNivelAcceso;
        private System.Windows.Forms.NumericUpDown nudNivelAcceso;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cboRol;
        private System.Windows.Forms.CheckBox chkCuentaTemporal;
        private System.Windows.Forms.Label lblVencimiento;
        private System.Windows.Forms.DateTimePicker dtpVencimiento;
        private System.Windows.Forms.Label lblResumenTitulo;
        private System.Windows.Forms.Label lblResUsuario;
        private System.Windows.Forms.Label lblResUsuarioVal;
        private System.Windows.Forms.Label lblResNombre;
        private System.Windows.Forms.Label lblResNombreVal;
        private System.Windows.Forms.Label lblResNivel;
        private System.Windows.Forms.Label lblResNivelVal;
        private System.Windows.Forms.Label lblResRol;
        private System.Windows.Forms.Label lblResRolVal;
        private System.Windows.Forms.Label lblResTipoCuenta;
        private System.Windows.Forms.Label lblResTipoCuentaVal;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.TabPage tabPermisos;
        private System.Windows.Forms.Label lblPermisosInfo;
        private System.Windows.Forms.TabPage tabAuditoria;
        private System.Windows.Forms.Label lblAuditoriaInfo;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
