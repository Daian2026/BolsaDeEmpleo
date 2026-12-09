namespace ProyectoGrupo4
{
    partial class FrmRegistroVentas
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
            this.btnNavVentas = new System.Windows.Forms.Button();
            this.btnNavProductos = new System.Windows.Forms.Button();
            this.btnNavClientes = new System.Windows.Forms.Button();
            this.btnNavFacturacion = new System.Windows.Forms.Button();
            this.btnNavReportes = new System.Windows.Forms.Button();
            this.pnlBottomGroup = new System.Windows.Forms.Panel();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.tabControlVentas = new System.Windows.Forms.TabControl();
            this.tabRegistro = new System.Windows.Forms.TabPage();
            this.lblSeccionTitulo = new System.Windows.Forms.Label();
            this.lblNumeroFactura = new System.Windows.Forms.Label();
            this.txtNumeroFactura = new System.Windows.Forms.TextBox();
            this.lblCajero = new System.Windows.Forms.Label();
            this.txtCajero = new System.Windows.Forms.TextBox();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.lblUnidades = new System.Windows.Forms.Label();
            this.nudUnidades = new System.Windows.Forms.NumericUpDown();
            this.lblMetodoPago = new System.Windows.Forms.Label();
            this.cboMetodoPago = new System.Windows.Forms.ComboBox();
            this.lblReferenciaPago = new System.Windows.Forms.Label();
            this.txtReferenciaPago = new System.Windows.Forms.TextBox();
            this.lblResumenTitulo = new System.Windows.Forms.Label();
            this.lblResFactura = new System.Windows.Forms.Label();
            this.lblResFacturaVal = new System.Windows.Forms.Label();
            this.lblResCajero = new System.Windows.Forms.Label();
            this.lblResCajeroVal = new System.Windows.Forms.Label();
            this.lblResSubtotal = new System.Windows.Forms.Label();
            this.lblResSubtotalVal = new System.Windows.Forms.Label();
            this.lblResUnidades = new System.Windows.Forms.Label();
            this.lblResUnidadesVal = new System.Windows.Forms.Label();
            this.lblResMetodo = new System.Windows.Forms.Label();
            this.lblResMetodoVal = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.tabHistorial = new System.Windows.Forms.TabPage();
            this.lblHistorialInfo = new System.Windows.Forms.Label();
            this.tabEstadisticas = new System.Windows.Forms.TabPage();
            this.lblEstadisticasInfo = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlSidebar.SuspendLayout();
            this.pnlNavGroup.SuspendLayout();
            this.pnlBottomGroup.SuspendLayout();
            this.tabControlVentas.SuspendLayout();
            this.tabRegistro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnidades)).BeginInit();
            this.tabHistorial.SuspendLayout();
            this.tabEstadisticas.SuspendLayout();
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
            this.lblSidebarTitulo.Size = new System.Drawing.Size(61, 21);
            this.lblSidebarTitulo.TabIndex = 0;
            this.lblSidebarTitulo.Text = "Ventas";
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
            this.pnlNavGroup.Controls.Add(this.btnNavReportes);
            this.pnlNavGroup.Controls.Add(this.btnNavFacturacion);
            this.pnlNavGroup.Controls.Add(this.btnNavClientes);
            this.pnlNavGroup.Controls.Add(this.btnNavProductos);
            this.pnlNavGroup.Controls.Add(this.btnNavVentas);
            this.pnlNavGroup.Location = new System.Drawing.Point(16, 114);
            this.pnlNavGroup.Name = "pnlNavGroup";
            this.pnlNavGroup.Size = new System.Drawing.Size(142, 186);
            this.pnlNavGroup.TabIndex = 2;
            // 
            // btnNavVentas
            // 
            this.btnNavVentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(142)))), ((int)(((byte)(158)))));
            this.btnNavVentas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(200)))), ((int)(((byte)(208)))));
            this.btnNavVentas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavVentas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNavVentas.ForeColor = System.Drawing.Color.White;
            this.btnNavVentas.Location = new System.Drawing.Point(6, 8);
            this.btnNavVentas.Name = "btnNavVentas";
            this.btnNavVentas.Size = new System.Drawing.Size(128, 28);
            this.btnNavVentas.TabIndex = 0;
            this.btnNavVentas.Text = "Registro Ventas";
            this.btnNavVentas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavVentas.UseVisualStyleBackColor = false;
            // 
            // btnNavProductos
            // 
            this.btnNavProductos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnNavProductos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnNavProductos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavProductos.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNavProductos.ForeColor = System.Drawing.Color.White;
            this.btnNavProductos.Location = new System.Drawing.Point(6, 42);
            this.btnNavProductos.Name = "btnNavProductos";
            this.btnNavProductos.Size = new System.Drawing.Size(128, 28);
            this.btnNavProductos.TabIndex = 1;
            this.btnNavProductos.Text = "Productos";
            this.btnNavProductos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavProductos.UseVisualStyleBackColor = false;
            // 
            // btnNavClientes
            // 
            this.btnNavClientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnNavClientes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnNavClientes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavClientes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNavClientes.ForeColor = System.Drawing.Color.White;
            this.btnNavClientes.Location = new System.Drawing.Point(6, 76);
            this.btnNavClientes.Name = "btnNavClientes";
            this.btnNavClientes.Size = new System.Drawing.Size(128, 28);
            this.btnNavClientes.TabIndex = 2;
            this.btnNavClientes.Text = "Clientes";
            this.btnNavClientes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavClientes.UseVisualStyleBackColor = false;
            // 
            // btnNavFacturacion
            // 
            this.btnNavFacturacion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnNavFacturacion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnNavFacturacion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavFacturacion.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNavFacturacion.ForeColor = System.Drawing.Color.White;
            this.btnNavFacturacion.Location = new System.Drawing.Point(6, 110);
            this.btnNavFacturacion.Name = "btnNavFacturacion";
            this.btnNavFacturacion.Size = new System.Drawing.Size(128, 28);
            this.btnNavFacturacion.TabIndex = 3;
            this.btnNavFacturacion.Text = "Facturación";
            this.btnNavFacturacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavFacturacion.UseVisualStyleBackColor = false;
            // 
            // btnNavReportes
            // 
            this.btnNavReportes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(126)))), ((int)(((byte)(141)))));
            this.btnNavReportes.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(185)))), ((int)(((byte)(193)))));
            this.btnNavReportes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReportes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnNavReportes.ForeColor = System.Drawing.Color.White;
            this.btnNavReportes.Location = new System.Drawing.Point(6, 144);
            this.btnNavReportes.Name = "btnNavReportes";
            this.btnNavReportes.Size = new System.Drawing.Size(128, 28);
            this.btnNavReportes.TabIndex = 4;
            this.btnNavReportes.Text = "Reportes";
            this.btnNavReportes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReportes.UseVisualStyleBackColor = false;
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
            // tabControlVentas
            // 
            this.tabControlVentas.Controls.Add(this.tabRegistro);
            this.tabControlVentas.Controls.Add(this.tabHistorial);
            this.tabControlVentas.Controls.Add(this.tabEstadisticas);
            this.tabControlVentas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlVentas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabControlVentas.Location = new System.Drawing.Point(175, 0);
            this.tabControlVentas.Name = "tabControlVentas";
            this.tabControlVentas.SelectedIndex = 0;
            this.tabControlVentas.Size = new System.Drawing.Size(645, 450);
            this.tabControlVentas.TabIndex = 1;
            // 
            // tabRegistro
            // 
            this.tabRegistro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.tabRegistro.Controls.Add(this.btnLimpiar);
            this.tabRegistro.Controls.Add(this.btnEditar);
            this.tabRegistro.Controls.Add(this.btnGuardar);
            this.tabRegistro.Controls.Add(this.lblResMetodoVal);
            this.tabRegistro.Controls.Add(this.lblResMetodo);
            this.tabRegistro.Controls.Add(this.lblResUnidadesVal);
            this.tabRegistro.Controls.Add(this.lblResUnidades);
            this.tabRegistro.Controls.Add(this.lblResSubtotalVal);
            this.tabRegistro.Controls.Add(this.lblResSubtotal);
            this.tabRegistro.Controls.Add(this.lblResCajeroVal);
            this.tabRegistro.Controls.Add(this.lblResCajero);
            this.tabRegistro.Controls.Add(this.lblResFacturaVal);
            this.tabRegistro.Controls.Add(this.lblResFactura);
            this.tabRegistro.Controls.Add(this.lblResumenTitulo);
            this.tabRegistro.Controls.Add(this.txtReferenciaPago);
            this.tabRegistro.Controls.Add(this.lblReferenciaPago);
            this.tabRegistro.Controls.Add(this.cboMetodoPago);
            this.tabRegistro.Controls.Add(this.lblMetodoPago);
            this.tabRegistro.Controls.Add(this.nudUnidades);
            this.tabRegistro.Controls.Add(this.lblUnidades);
            this.tabRegistro.Controls.Add(this.txtSubtotal);
            this.tabRegistro.Controls.Add(this.lblSubtotal);
            this.tabRegistro.Controls.Add(this.txtCajero);
            this.tabRegistro.Controls.Add(this.lblCajero);
            this.tabRegistro.Controls.Add(this.txtNumeroFactura);
            this.tabRegistro.Controls.Add(this.lblNumeroFactura);
            this.tabRegistro.Controls.Add(this.lblSeccionTitulo);
            this.tabRegistro.Location = new System.Drawing.Point(4, 24);
            this.tabRegistro.Name = "tabRegistro";
            this.tabRegistro.Padding = new System.Windows.Forms.Padding(3);
            this.tabRegistro.Size = new System.Drawing.Size(637, 422);
            this.tabRegistro.TabIndex = 0;
            this.tabRegistro.Text = "Datos de la Venta";
            // 
            // lblSeccionTitulo
            // 
            this.lblSeccionTitulo.AutoSize = true;
            this.lblSeccionTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSeccionTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblSeccionTitulo.Location = new System.Drawing.Point(18, 16);
            this.lblSeccionTitulo.Name = "lblSeccionTitulo";
            this.lblSeccionTitulo.Size = new System.Drawing.Size(159, 19);
            this.lblSeccionTitulo.TabIndex = 0;
            this.lblSeccionTitulo.Text = "Información de la Venta";
            // 
            // lblNumeroFactura
            // 
            this.lblNumeroFactura.AutoSize = true;
            this.lblNumeroFactura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblNumeroFactura.Location = new System.Drawing.Point(18, 54);
            this.lblNumeroFactura.Name = "lblNumeroFactura";
            this.lblNumeroFactura.Size = new System.Drawing.Size(113, 15);
            this.lblNumeroFactura.TabIndex = 1;
            this.lblNumeroFactura.Text = "Número de Factura:";
            // 
            // txtNumeroFactura
            // 
            this.txtNumeroFactura.Location = new System.Drawing.Point(145, 51);
            this.txtNumeroFactura.MaxLength = 15;
            this.txtNumeroFactura.Name = "txtNumeroFactura";
            this.txtNumeroFactura.Size = new System.Drawing.Size(210, 23);
            this.txtNumeroFactura.TabIndex = 2;
            this.txtNumeroFactura.TextChanged += new System.EventHandler(this.Campos_TextChanged);
            this.txtNumeroFactura.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumeroFactura_KeyPress);
            this.txtNumeroFactura.Validating += new System.ComponentModel.CancelEventHandler(this.txtNumeroFactura_Validating);
            // 
            // lblCajero
            // 
            this.lblCajero.AutoSize = true;
            this.lblCajero.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblCajero.Location = new System.Drawing.Point(18, 92);
            this.lblCajero.Name = "lblCajero";
            this.lblCajero.Size = new System.Drawing.Size(44, 15);
            this.lblCajero.TabIndex = 3;
            this.lblCajero.Text = "Cajero:";
            // 
            // txtCajero
            // 
            this.txtCajero.Location = new System.Drawing.Point(145, 89);
            this.txtCajero.MaxLength = 60;
            this.txtCajero.Name = "txtCajero";
            this.txtCajero.Size = new System.Drawing.Size(210, 23);
            this.txtCajero.TabIndex = 4;
            this.txtCajero.TextChanged += new System.EventHandler(this.Campos_TextChanged);
            this.txtCajero.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCajero_KeyPress);
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblSubtotal.Location = new System.Drawing.Point(18, 130);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(54, 15);
            this.lblSubtotal.TabIndex = 5;
            this.lblSubtotal.Text = "Subtotal:";
            // 
            // txtSubtotal
            // 
            this.txtSubtotal.Location = new System.Drawing.Point(145, 127);
            this.txtSubtotal.MaxLength = 12;
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.Size = new System.Drawing.Size(210, 23);
            this.txtSubtotal.TabIndex = 6;
            this.txtSubtotal.TextChanged += new System.EventHandler(this.Campos_TextChanged);
            this.txtSubtotal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSubtotal_KeyPress);
            // 
            // lblUnidades
            // 
            this.lblUnidades.AutoSize = true;
            this.lblUnidades.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblUnidades.Location = new System.Drawing.Point(18, 168);
            this.lblUnidades.Name = "lblUnidades";
            this.lblUnidades.Size = new System.Drawing.Size(59, 15);
            this.lblUnidades.TabIndex = 7;
            this.lblUnidades.Text = "Unidades:";
            // 
            // nudUnidades
            // 
            this.nudUnidades.Location = new System.Drawing.Point(145, 165);
            this.nudUnidades.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudUnidades.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudUnidades.Name = "nudUnidades";
            this.nudUnidades.Size = new System.Drawing.Size(210, 23);
            this.nudUnidades.TabIndex = 8;
            this.nudUnidades.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudUnidades.ValueChanged += new System.EventHandler(this.nudUnidades_ValueChanged);
            // 
            // lblMetodoPago
            // 
            this.lblMetodoPago.AutoSize = true;
            this.lblMetodoPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblMetodoPago.Location = new System.Drawing.Point(18, 206);
            this.lblMetodoPago.Name = "lblMetodoPago";
            this.lblMetodoPago.Size = new System.Drawing.Size(96, 15);
            this.lblMetodoPago.TabIndex = 9;
            this.lblMetodoPago.Text = "Método de Pago:";
            // 
            // cboMetodoPago
            // 
            this.cboMetodoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMetodoPago.FormattingEnabled = true;
            this.cboMetodoPago.Items.AddRange(new object[] {
            "Efectivo",
            "Tarjeta",
            "Transferencia"});
            this.cboMetodoPago.Location = new System.Drawing.Point(145, 203);
            this.cboMetodoPago.Name = "cboMetodoPago";
            this.cboMetodoPago.Size = new System.Drawing.Size(210, 23);
            this.cboMetodoPago.TabIndex = 10;
            this.cboMetodoPago.SelectedIndexChanged += new System.EventHandler(this.cboMetodoPago_SelectedIndexChanged);
            // 
            // lblReferenciaPago
            // 
            this.lblReferenciaPago.AutoSize = true;
            this.lblReferenciaPago.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblReferenciaPago.Location = new System.Drawing.Point(18, 244);
            this.lblReferenciaPago.Name = "lblReferenciaPago";
            this.lblReferenciaPago.Size = new System.Drawing.Size(113, 15);
            this.lblReferenciaPago.TabIndex = 11;
            this.lblReferenciaPago.Text = "Referencia de Pago:";
            // 
            // txtReferenciaPago
            // 
            this.txtReferenciaPago.Enabled = false;
            this.txtReferenciaPago.Location = new System.Drawing.Point(145, 241);
            this.txtReferenciaPago.MaxLength = 30;
            this.txtReferenciaPago.Name = "txtReferenciaPago";
            this.txtReferenciaPago.Size = new System.Drawing.Size(210, 23);
            this.txtReferenciaPago.TabIndex = 12;
            // 
            // lblResumenTitulo
            // 
            this.lblResumenTitulo.AutoSize = true;
            this.lblResumenTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResumenTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblResumenTitulo.Location = new System.Drawing.Point(410, 16);
            this.lblResumenTitulo.Name = "lblResumenTitulo";
            this.lblResumenTitulo.Size = new System.Drawing.Size(145, 19);
            this.lblResumenTitulo.TabIndex = 13;
            this.lblResumenTitulo.Text = "Resumen de la Venta";
            // 
            // lblResFactura
            // 
            this.lblResFactura.AutoSize = true;
            this.lblResFactura.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblResFactura.Location = new System.Drawing.Point(410, 54);
            this.lblResFactura.Name = "lblResFactura";
            this.lblResFactura.Size = new System.Drawing.Size(49, 15);
            this.lblResFactura.TabIndex = 14;
            this.lblResFactura.Text = "Factura:";
            // 
            // lblResFacturaVal
            // 
            this.lblResFacturaVal.AutoSize = true;
            this.lblResFacturaVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResFacturaVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.lblResFacturaVal.Location = new System.Drawing.Point(485, 54);
            this.lblResFacturaVal.Name = "lblResFacturaVal";
            this.lblResFacturaVal.Size = new System.Drawing.Size(18, 15);
            this.lblResFacturaVal.TabIndex = 15;
            this.lblResFacturaVal.Text = "—";
            // 
            // lblResCajero
            // 
            this.lblResCajero.AutoSize = true;
            this.lblResCajero.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblResCajero.Location = new System.Drawing.Point(410, 92);
            this.lblResCajero.Name = "lblResCajero";
            this.lblResCajero.Size = new System.Drawing.Size(44, 15);
            this.lblResCajero.TabIndex = 16;
            this.lblResCajero.Text = "Cajero:";
            // 
            // lblResCajeroVal
            // 
            this.lblResCajeroVal.AutoSize = true;
            this.lblResCajeroVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResCajeroVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.lblResCajeroVal.Location = new System.Drawing.Point(485, 92);
            this.lblResCajeroVal.Name = "lblResCajeroVal";
            this.lblResCajeroVal.Size = new System.Drawing.Size(18, 15);
            this.lblResCajeroVal.TabIndex = 17;
            this.lblResCajeroVal.Text = "—";
            // 
            // lblResSubtotal
            // 
            this.lblResSubtotal.AutoSize = true;
            this.lblResSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblResSubtotal.Location = new System.Drawing.Point(410, 130);
            this.lblResSubtotal.Name = "lblResSubtotal";
            this.lblResSubtotal.Size = new System.Drawing.Size(54, 15);
            this.lblResSubtotal.TabIndex = 18;
            this.lblResSubtotal.Text = "Subtotal:";
            // 
            // lblResSubtotalVal
            // 
            this.lblResSubtotalVal.AutoSize = true;
            this.lblResSubtotalVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResSubtotalVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.lblResSubtotalVal.Location = new System.Drawing.Point(485, 130);
            this.lblResSubtotalVal.Name = "lblResSubtotalVal";
            this.lblResSubtotalVal.Size = new System.Drawing.Size(42, 15);
            this.lblResSubtotalVal.TabIndex = 19;
            this.lblResSubtotalVal.Text = "$ 0.00";
            // 
            // lblResUnidades
            // 
            this.lblResUnidades.AutoSize = true;
            this.lblResUnidades.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblResUnidades.Location = new System.Drawing.Point(410, 168);
            this.lblResUnidades.Name = "lblResUnidades";
            this.lblResUnidades.Size = new System.Drawing.Size(59, 15);
            this.lblResUnidades.TabIndex = 20;
            this.lblResUnidades.Text = "Unidades:";
            // 
            // lblResUnidadesVal
            // 
            this.lblResUnidadesVal.AutoSize = true;
            this.lblResUnidadesVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResUnidadesVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.lblResUnidadesVal.Location = new System.Drawing.Point(485, 168);
            this.lblResUnidadesVal.Name = "lblResUnidadesVal";
            this.lblResUnidadesVal.Size = new System.Drawing.Size(14, 15);
            this.lblResUnidadesVal.TabIndex = 21;
            this.lblResUnidadesVal.Text = "1";
            // 
            // lblResMetodo
            // 
            this.lblResMetodo.AutoSize = true;
            this.lblResMetodo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblResMetodo.Location = new System.Drawing.Point(410, 206);
            this.lblResMetodo.Name = "lblResMetodo";
            this.lblResMetodo.Size = new System.Drawing.Size(52, 15);
            this.lblResMetodo.TabIndex = 22;
            this.lblResMetodo.Text = "Método:";
            // 
            // lblResMetodoVal
            // 
            this.lblResMetodoVal.AutoSize = true;
            this.lblResMetodoVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResMetodoVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(114)))), ((int)(((byte)(129)))));
            this.lblResMetodoVal.Location = new System.Drawing.Point(485, 206);
            this.lblResMetodoVal.Name = "lblResMetodoVal";
            this.lblResMetodoVal.Size = new System.Drawing.Size(18, 15);
            this.lblResMetodoVal.TabIndex = 23;
            this.lblResMetodoVal.Text = "—";
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.White;
            this.btnGuardar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Location = new System.Drawing.Point(18, 355);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(90, 28);
            this.btnGuardar.TabIndex = 24;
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
            this.btnEditar.TabIndex = 25;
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
            this.btnLimpiar.TabIndex = 26;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // tabHistorial
            // 
            this.tabHistorial.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.tabHistorial.Controls.Add(this.lblHistorialInfo);
            this.tabHistorial.Location = new System.Drawing.Point(4, 24);
            this.tabHistorial.Name = "tabHistorial";
            this.tabHistorial.Padding = new System.Windows.Forms.Padding(3);
            this.tabHistorial.Size = new System.Drawing.Size(637, 422);
            this.tabHistorial.TabIndex = 1;
            this.tabHistorial.Text = "Historial de Ventas";
            // 
            // lblHistorialInfo
            // 
            this.lblHistorialInfo.AutoSize = true;
            this.lblHistorialInfo.Location = new System.Drawing.Point(20, 22);
            this.lblHistorialInfo.Name = "lblHistorialInfo";
            this.lblHistorialInfo.Size = new System.Drawing.Size(218, 15);
            this.lblHistorialInfo.TabIndex = 0;
            this.lblHistorialInfo.Text = "Módulo de consulta de ventas registradas.";
            // 
            // tabEstadisticas
            // 
            this.tabEstadisticas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.tabEstadisticas.Controls.Add(this.lblEstadisticasInfo);
            this.tabEstadisticas.Location = new System.Drawing.Point(4, 24);
            this.tabEstadisticas.Name = "tabEstadisticas";
            this.tabEstadisticas.Padding = new System.Windows.Forms.Padding(3);
            this.tabEstadisticas.Size = new System.Drawing.Size(637, 422);
            this.tabEstadisticas.TabIndex = 2;
            this.tabEstadisticas.Text = "Reportes y Cierre";
            // 
            // lblEstadisticasInfo
            // 
            this.lblEstadisticasInfo.AutoSize = true;
            this.lblEstadisticasInfo.Location = new System.Drawing.Point(20, 22);
            this.lblEstadisticasInfo.Name = "lblEstadisticasInfo";
            this.lblEstadisticasInfo.Size = new System.Drawing.Size(202, 15);
            this.lblEstadisticasInfo.TabIndex = 0;
            this.lblEstadisticasInfo.Text = "Módulo de reportes y cierre de caja.";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // FrmRegistroVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 450);
            this.Controls.Add(this.tabControlVentas);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmRegistroVentas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ProyectoGrupo4 - Registro de Ventas";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlNavGroup.ResumeLayout(false);
            this.pnlBottomGroup.ResumeLayout(false);
            this.tabControlVentas.ResumeLayout(false);
            this.tabRegistro.ResumeLayout(false);
            this.tabRegistro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudUnidades)).EndInit();
            this.tabHistorial.ResumeLayout(false);
            this.tabHistorial.PerformLayout();
            this.tabEstadisticas.ResumeLayout(false);
            this.tabEstadisticas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblSidebarTitulo;
        private System.Windows.Forms.Button btnNavInicio;
        private System.Windows.Forms.Panel pnlNavGroup;
        private System.Windows.Forms.Button btnNavVentas;
        private System.Windows.Forms.Button btnNavProductos;
        private System.Windows.Forms.Button btnNavClientes;
        private System.Windows.Forms.Button btnNavFacturacion;
        private System.Windows.Forms.Button btnNavReportes;
        private System.Windows.Forms.Panel pnlBottomGroup;
        private System.Windows.Forms.Button btnCerrarSesion;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.TabControl tabControlVentas;
        private System.Windows.Forms.TabPage tabRegistro;
        private System.Windows.Forms.Label lblSeccionTitulo;
        private System.Windows.Forms.Label lblNumeroFactura;
        private System.Windows.Forms.TextBox txtNumeroFactura;
        private System.Windows.Forms.Label lblCajero;
        private System.Windows.Forms.TextBox txtCajero;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Label lblUnidades;
        private System.Windows.Forms.NumericUpDown nudUnidades;
        private System.Windows.Forms.Label lblMetodoPago;
        private System.Windows.Forms.ComboBox cboMetodoPago;
        private System.Windows.Forms.Label lblReferenciaPago;
        private System.Windows.Forms.TextBox txtReferenciaPago;
        private System.Windows.Forms.Label lblResumenTitulo;
        private System.Windows.Forms.Label lblResFactura;
        private System.Windows.Forms.Label lblResFacturaVal;
        private System.Windows.Forms.Label lblResCajero;
        private System.Windows.Forms.Label lblResCajeroVal;
        private System.Windows.Forms.Label lblResSubtotal;
        private System.Windows.Forms.Label lblResSubtotalVal;
        private System.Windows.Forms.Label lblResUnidades;
        private System.Windows.Forms.Label lblResUnidadesVal;
        private System.Windows.Forms.Label lblResMetodo;
        private System.Windows.Forms.Label lblResMetodoVal;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.TabPage tabHistorial;
        private System.Windows.Forms.Label lblHistorialInfo;
        private System.Windows.Forms.TabPage tabEstadisticas;
        private System.Windows.Forms.Label lblEstadisticasInfo;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}
