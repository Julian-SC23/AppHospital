namespace AppHospital.Formularios
{
    partial class FormPacientes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.panelFiltros = new System.Windows.Forms.Panel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblFiltroPrioridad = new System.Windows.Forms.Label();
            this.cmbFiltroPrioridad = new System.Windows.Forms.ComboBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.dgvPacientes = new System.Windows.Forms.DataGridView();
            this.panelDetalle = new System.Windows.Forms.Panel();
            this.lblDetalleTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblApellido = new System.Windows.Forms.Label();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.lblCurp = new System.Windows.Forms.Label();
            this.txtCurp = new System.Windows.Forms.TextBox();
            this.lblFechaNac = new System.Windows.Forms.Label();
            this.dtpFechaNac = new System.Windows.Forms.DateTimePicker();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPrioridad = new System.Windows.Forms.Label();
            this.cmbPrioridad = new System.Windows.Forms.ComboBox();
            this.chkActivo = new System.Windows.Forms.CheckBox();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.lblEdad = new System.Windows.Forms.Label();
            this.txtEdad = new System.Windows.Forms.TextBox();

            this.panelTop.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPacientes)).BeginInit();
            this.panelDetalle.SuspendLayout();
            this.panelBotones.SuspendLayout();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.panelTop.Controls.Add(this.lblTitulo);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Size = new System.Drawing.Size(1100, 55);

            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 13);
            this.lblTitulo.Text = "Gestión de Pacientes";

            // panelFiltros
            this.panelFiltros.BackColor = System.Drawing.Color.FromArgb(227, 242, 253);
            this.panelFiltros.Controls.Add(this.lblBuscar);
            this.panelFiltros.Controls.Add(this.txtBuscar);
            this.panelFiltros.Controls.Add(this.lblFiltroPrioridad);
            this.panelFiltros.Controls.Add(this.cmbFiltroPrioridad);
            this.panelFiltros.Controls.Add(this.btnBuscar);
            this.panelFiltros.Controls.Add(this.btnNuevo);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 55);
            this.panelFiltros.Size = new System.Drawing.Size(1100, 55);
            this.panelFiltros.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);

            // lblBuscar
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblBuscar.Location = new System.Drawing.Point(12, 18);
            this.lblBuscar.Text = "Buscar:";

            // txtBuscar
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBuscar.Location = new System.Drawing.Point(70, 15);
            this.txtBuscar.Size = new System.Drawing.Size(220, 23);
            this.txtBuscar.PlaceholderText = "Nombre, apellido o CURP...";

            // lblFiltroPrioridad
            this.lblFiltroPrioridad.AutoSize = true;
            this.lblFiltroPrioridad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltroPrioridad.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblFiltroPrioridad.Location = new System.Drawing.Point(305, 18);
            this.lblFiltroPrioridad.Text = "Prioridad:";

            // cmbFiltroPrioridad
            this.cmbFiltroPrioridad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroPrioridad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFiltroPrioridad.Items.AddRange(new object[] { "Todas", "1 - Urgente", "2 - Alta", "3 - Media", "4 - Baja" });
            this.cmbFiltroPrioridad.Location = new System.Drawing.Point(375, 14);
            this.cmbFiltroPrioridad.Size = new System.Drawing.Size(130, 23);
            this.cmbFiltroPrioridad.SelectedIndex = 0;

            // btnBuscar
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(520, 13);
            this.btnBuscar.Size = new System.Drawing.Size(90, 28);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnNuevo
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(2, 136, 209);
            this.btnNuevo.FlatAppearance.BorderSize = 0;
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.Location = new System.Drawing.Point(625, 13);
            this.btnNuevo.Size = new System.Drawing.Size(110, 28);
            this.btnNuevo.Text = "+ Nuevo Paciente";
            this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;

            // dgvPacientes
            this.dgvPacientes.AllowUserToAddRows = false;
            this.dgvPacientes.AllowUserToDeleteRows = false;
            this.dgvPacientes.BackgroundColor = System.Drawing.Color.White;
            this.dgvPacientes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPacientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPacientes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.dgvPacientes.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvPacientes.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvPacientes.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvPacientes.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(187, 222, 251);
            this.dgvPacientes.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvPacientes.Location = new System.Drawing.Point(0, 110);
            this.dgvPacientes.MultiSelect = false;
            this.dgvPacientes.ReadOnly = true;
            this.dgvPacientes.RowHeadersVisible = false;
            this.dgvPacientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPacientes.Size = new System.Drawing.Size(660, 460);
            this.dgvPacientes.GridColor = System.Drawing.Color.FromArgb(207, 226, 255);

            // panelDetalle
            this.panelDetalle.BackColor = System.Drawing.Color.White;
            this.panelDetalle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDetalle.Controls.Add(this.lblDetalleTitulo);
            this.panelDetalle.Controls.Add(this.lblNombre);
            this.panelDetalle.Controls.Add(this.txtNombre);
            this.panelDetalle.Controls.Add(this.lblApellido);
            this.panelDetalle.Controls.Add(this.txtApellido);
            this.panelDetalle.Controls.Add(this.lblCurp);
            this.panelDetalle.Controls.Add(this.txtCurp);
            this.panelDetalle.Controls.Add(this.lblFechaNac);
            this.panelDetalle.Controls.Add(this.dtpFechaNac);
            this.panelDetalle.Controls.Add(this.lblEdad);
            this.panelDetalle.Controls.Add(this.txtEdad);
            this.panelDetalle.Controls.Add(this.lblTelefono);
            this.panelDetalle.Controls.Add(this.txtTelefono);
            this.panelDetalle.Controls.Add(this.lblEmail);
            this.panelDetalle.Controls.Add(this.txtEmail);
            this.panelDetalle.Controls.Add(this.lblPrioridad);
            this.panelDetalle.Controls.Add(this.cmbPrioridad);
            this.panelDetalle.Controls.Add(this.chkActivo);
            this.panelDetalle.Controls.Add(this.panelBotones);
            this.panelDetalle.Location = new System.Drawing.Point(670, 110);
            this.panelDetalle.Size = new System.Drawing.Size(415, 460);

            // lblDetalleTitulo
            this.lblDetalleTitulo.BackColor = System.Drawing.Color.FromArgb(227, 242, 253);
            this.lblDetalleTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetalleTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetalleTitulo.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblDetalleTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblDetalleTitulo.Size = new System.Drawing.Size(413, 32);
            this.lblDetalleTitulo.Text = "  Detalle del Paciente";
            this.lblDetalleTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblNombre
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNombre.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblNombre.Location = new System.Drawing.Point(15, 45);
            this.lblNombre.Text = "Nombre *";

            // txtNombre
            this.txtNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNombre.Location = new System.Drawing.Point(15, 62);
            this.txtNombre.MaxLength = 80;
            this.txtNombre.Size = new System.Drawing.Size(185, 23);

            // lblApellido
            this.lblApellido.AutoSize = true;
            this.lblApellido.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblApellido.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblApellido.Location = new System.Drawing.Point(210, 45);
            this.lblApellido.Text = "Apellido *";

            // txtApellido
            this.txtApellido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtApellido.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtApellido.Location = new System.Drawing.Point(210, 62);
            this.txtApellido.MaxLength = 80;
            this.txtApellido.Size = new System.Drawing.Size(185, 23);

            // lblCurp
            this.lblCurp.AutoSize = true;
            this.lblCurp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCurp.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblCurp.Location = new System.Drawing.Point(15, 95);
            this.lblCurp.Text = "CURP";

            // txtCurp
            this.txtCurp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCurp.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCurp.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCurp.Location = new System.Drawing.Point(15, 112);
            this.txtCurp.MaxLength = 18;
            this.txtCurp.Size = new System.Drawing.Size(185, 23);

            // lblFechaNac
            this.lblFechaNac.AutoSize = true;
            this.lblFechaNac.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFechaNac.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblFechaNac.Location = new System.Drawing.Point(210, 95);
            this.lblFechaNac.Text = "Fecha de Nacimiento";

            // dtpFechaNac
            this.dtpFechaNac.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaNac.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaNac.Location = new System.Drawing.Point(210, 112);
            this.dtpFechaNac.Size = new System.Drawing.Size(185, 23);

            // lblEdad
            this.lblEdad.AutoSize = true;
            this.lblEdad.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEdad.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblEdad.Location = new System.Drawing.Point(15, 145);
            this.lblEdad.Text = "Edad (calculada)";

            // txtEdad
            this.txtEdad.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.txtEdad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEdad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEdad.Location = new System.Drawing.Point(15, 162);
            this.txtEdad.ReadOnly = true;
            this.txtEdad.Size = new System.Drawing.Size(80, 23);

            // lblTelefono
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTelefono.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblTelefono.Location = new System.Drawing.Point(15, 195);
            this.lblTelefono.Text = "Teléfono";

            // txtTelefono
            this.txtTelefono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelefono.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTelefono.Location = new System.Drawing.Point(15, 212);
            this.txtTelefono.MaxLength = 15;
            this.txtTelefono.Size = new System.Drawing.Size(185, 23);

            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblEmail.Location = new System.Drawing.Point(210, 195);
            this.lblEmail.Text = "Email";

            // txtEmail
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEmail.Location = new System.Drawing.Point(210, 212);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Size = new System.Drawing.Size(185, 23);

            // lblPrioridad
            this.lblPrioridad.AutoSize = true;
            this.lblPrioridad.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPrioridad.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblPrioridad.Location = new System.Drawing.Point(15, 245);
            this.lblPrioridad.Text = "Prioridad *";

            // cmbPrioridad
            this.cmbPrioridad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrioridad.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPrioridad.Items.AddRange(new object[] { "1 - Urgente", "2 - Alta", "3 - Media", "4 - Baja" });
            this.cmbPrioridad.Location = new System.Drawing.Point(15, 262);
            this.cmbPrioridad.Size = new System.Drawing.Size(185, 23);
            this.cmbPrioridad.SelectedIndex = 2;

            // chkActivo
            this.chkActivo.AutoSize = true;
            this.chkActivo.Checked = true;
            this.chkActivo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActivo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkActivo.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.chkActivo.Location = new System.Drawing.Point(210, 265);
            this.chkActivo.Text = "Paciente Activo";

            // panelBotones
            this.panelBotones.BackColor = System.Drawing.Color.FromArgb(227, 242, 253);
            this.panelBotones.Controls.Add(this.btnGuardar);
            this.panelBotones.Controls.Add(this.btnEliminar);
            this.panelBotones.Controls.Add(this.btnCancelar);
            this.panelBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBotones.Size = new System.Drawing.Size(413, 50);

            // btnGuardar
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(10, 10);
            this.btnGuardar.Size = new System.Drawing.Size(110, 30);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnEliminar
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(183, 28, 28);
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(130, 10);
            this.btnEliminar.Size = new System.Drawing.Size(110, 30);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnCancelar
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(96, 125, 139);
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(250, 10);
            this.btnCancelar.Size = new System.Drawing.Size(110, 30);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;

            // FormPacientes
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 255);
            this.ClientSize = new System.Drawing.Size(1100, 580);
            this.Controls.Add(this.dgvPacientes);
            this.Controls.Add(this.panelDetalle);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelTop);
            this.Name = "FormPacientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Pacientes — Sistema Hospitalario";

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPacientes)).EndInit();
            this.panelDetalle.ResumeLayout(false);
            this.panelDetalle.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblFiltroPrioridad;
        private System.Windows.Forms.ComboBox cmbFiltroPrioridad;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.DataGridView dgvPacientes;
        private System.Windows.Forms.Panel panelDetalle;
        private System.Windows.Forms.Label lblDetalleTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.Label lblCurp;
        private System.Windows.Forms.TextBox txtCurp;
        private System.Windows.Forms.Label lblFechaNac;
        private System.Windows.Forms.DateTimePicker dtpFechaNac;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.TextBox txtEdad;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPrioridad;
        private System.Windows.Forms.ComboBox cmbPrioridad;
        private System.Windows.Forms.CheckBox chkActivo;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCancelar;
    }
}