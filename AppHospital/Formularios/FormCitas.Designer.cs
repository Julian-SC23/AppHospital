namespace AppHospital.Formularios
{
    partial class FormCitas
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
            this.lblFiltroFechaDesde = new System.Windows.Forms.Label();
            this.dtpFiltroDesde = new System.Windows.Forms.DateTimePicker();
            this.lblFiltroFechaHasta = new System.Windows.Forms.Label();
            this.dtpFiltroHasta = new System.Windows.Forms.DateTimePicker();
            this.lblFiltroEstado = new System.Windows.Forms.Label();
            this.cmbFiltroEstado = new System.Windows.Forms.ComboBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.dgvCitas = new System.Windows.Forms.DataGridView();
            this.panelDetalle = new System.Windows.Forms.Panel();
            this.lblDetalleTitulo = new System.Windows.Forms.Label();
            this.lblPaciente = new System.Windows.Forms.Label();
            this.cmbPaciente = new System.Windows.Forms.ComboBox();
            this.lblMedico = new System.Windows.Forms.Label();
            this.cmbMedico = new System.Windows.Forms.ComboBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lblHora = new System.Windows.Forms.Label();
            this.txtHora = new System.Windows.Forms.TextBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.cmbEstado = new System.Windows.Forms.ComboBox();
            this.lblMotivo = new System.Windows.Forms.Label();
            this.txtMotivo = new System.Windows.Forms.TextBox();
            this.lblNotas = new System.Windows.Forms.Label();
            this.txtNotas = new System.Windows.Forms.TextBox();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();

            this.panelTop.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCitas)).BeginInit();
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
            this.lblTitulo.Text = "Gestión de Citas";

            // panelFiltros
            this.panelFiltros.BackColor = System.Drawing.Color.FromArgb(227, 242, 253);
            this.panelFiltros.Controls.Add(this.lblFiltroFechaDesde);
            this.panelFiltros.Controls.Add(this.dtpFiltroDesde);
            this.panelFiltros.Controls.Add(this.lblFiltroFechaHasta);
            this.panelFiltros.Controls.Add(this.dtpFiltroHasta);
            this.panelFiltros.Controls.Add(this.lblFiltroEstado);
            this.panelFiltros.Controls.Add(this.cmbFiltroEstado);
            this.panelFiltros.Controls.Add(this.btnBuscar);
            this.panelFiltros.Controls.Add(this.btnNuevo);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 55);
            this.panelFiltros.Size = new System.Drawing.Size(1100, 55);

            // lblFiltroFechaDesde
            this.lblFiltroFechaDesde.AutoSize = true;
            this.lblFiltroFechaDesde.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltroFechaDesde.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblFiltroFechaDesde.Location = new System.Drawing.Point(12, 18);
            this.lblFiltroFechaDesde.Text = "Desde:";

            // dtpFiltroDesde
            this.dtpFiltroDesde.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFiltroDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltroDesde.Location = new System.Drawing.Point(65, 14);
            this.dtpFiltroDesde.Size = new System.Drawing.Size(110, 23);

            // lblFiltroFechaHasta
            this.lblFiltroFechaHasta.AutoSize = true;
            this.lblFiltroFechaHasta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltroFechaHasta.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblFiltroFechaHasta.Location = new System.Drawing.Point(188, 18);
            this.lblFiltroFechaHasta.Text = "Hasta:";

            // dtpFiltroHasta
            this.dtpFiltroHasta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFiltroHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFiltroHasta.Location = new System.Drawing.Point(235, 14);
            this.dtpFiltroHasta.Size = new System.Drawing.Size(110, 23);

            // lblFiltroEstado
            this.lblFiltroEstado.AutoSize = true;
            this.lblFiltroEstado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltroEstado.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblFiltroEstado.Location = new System.Drawing.Point(360, 18);
            this.lblFiltroEstado.Text = "Estado:";

            // cmbFiltroEstado
            this.cmbFiltroEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFiltroEstado.Items.AddRange(new object[] { "Todos", "PENDIENTE", "ATENDIDA", "CANCELADA" });
            this.cmbFiltroEstado.Location = new System.Drawing.Point(413, 14);
            this.cmbFiltroEstado.Size = new System.Drawing.Size(120, 23);
            this.cmbFiltroEstado.SelectedIndex = 0;

            // btnBuscar
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(548, 13);
            this.btnBuscar.Size = new System.Drawing.Size(90, 28);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnNuevo
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(2, 136, 209);
            this.btnNuevo.FlatAppearance.BorderSize = 0;
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.Location = new System.Drawing.Point(650, 13);
            this.btnNuevo.Size = new System.Drawing.Size(100, 28);
            this.btnNuevo.Text = "+ Nueva Cita";
            this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;

            // dgvCitas
            this.dgvCitas.AllowUserToAddRows = false;
            this.dgvCitas.AllowUserToDeleteRows = false;
            this.dgvCitas.BackgroundColor = System.Drawing.Color.White;
            this.dgvCitas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCitas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.dgvCitas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvCitas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvCitas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCitas.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvCitas.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(187, 222, 251);
            this.dgvCitas.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvCitas.GridColor = System.Drawing.Color.FromArgb(207, 226, 255);
            this.dgvCitas.Location = new System.Drawing.Point(0, 110);
            this.dgvCitas.MultiSelect = false;
            this.dgvCitas.ReadOnly = true;
            this.dgvCitas.RowHeadersVisible = false;
            this.dgvCitas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCitas.Size = new System.Drawing.Size(660, 480);

            // panelDetalle
            this.panelDetalle.BackColor = System.Drawing.Color.White;
            this.panelDetalle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDetalle.Controls.Add(this.lblDetalleTitulo);
            this.panelDetalle.Controls.Add(this.lblPaciente);
            this.panelDetalle.Controls.Add(this.cmbPaciente);
            this.panelDetalle.Controls.Add(this.lblMedico);
            this.panelDetalle.Controls.Add(this.cmbMedico);
            this.panelDetalle.Controls.Add(this.lblFecha);
            this.panelDetalle.Controls.Add(this.dtpFecha);
            this.panelDetalle.Controls.Add(this.lblHora);
            this.panelDetalle.Controls.Add(this.txtHora);
            this.panelDetalle.Controls.Add(this.lblEstado);
            this.panelDetalle.Controls.Add(this.cmbEstado);
            this.panelDetalle.Controls.Add(this.lblMotivo);
            this.panelDetalle.Controls.Add(this.txtMotivo);
            this.panelDetalle.Controls.Add(this.lblNotas);
            this.panelDetalle.Controls.Add(this.txtNotas);
            this.panelDetalle.Controls.Add(this.panelBotones);
            this.panelDetalle.Location = new System.Drawing.Point(670, 110);
            this.panelDetalle.Size = new System.Drawing.Size(415, 480);

            // lblDetalleTitulo
            this.lblDetalleTitulo.BackColor = System.Drawing.Color.FromArgb(227, 242, 253);
            this.lblDetalleTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetalleTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetalleTitulo.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblDetalleTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblDetalleTitulo.Size = new System.Drawing.Size(413, 32);
            this.lblDetalleTitulo.Text = "  Detalle de la Cita";
            this.lblDetalleTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblPaciente
            this.lblPaciente.AutoSize = true;
            this.lblPaciente.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPaciente.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblPaciente.Location = new System.Drawing.Point(15, 45);
            this.lblPaciente.Text = "Paciente *";

            // cmbPaciente
            this.cmbPaciente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaciente.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPaciente.Location = new System.Drawing.Point(15, 62);
            this.cmbPaciente.Size = new System.Drawing.Size(385, 23);

            // lblMedico
            this.lblMedico.AutoSize = true;
            this.lblMedico.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMedico.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblMedico.Location = new System.Drawing.Point(15, 95);
            this.lblMedico.Text = "Médico *";

            // cmbMedico
            this.cmbMedico.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMedico.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbMedico.Location = new System.Drawing.Point(15, 112);
            this.cmbMedico.Size = new System.Drawing.Size(385, 23);

            // lblFecha
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblFecha.Location = new System.Drawing.Point(15, 145);
            this.lblFecha.Text = "Fecha *";

            // dtpFecha
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(15, 162);
            this.dtpFecha.Size = new System.Drawing.Size(155, 23);

            // lblHora
            this.lblHora.AutoSize = true;
            this.lblHora.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblHora.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblHora.Location = new System.Drawing.Point(190, 145);
            this.lblHora.Text = "Hora * (HH:MM)";

            // txtHora
            this.txtHora.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHora.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtHora.Location = new System.Drawing.Point(190, 162);
            this.txtHora.MaxLength = 5;
            this.txtHora.Size = new System.Drawing.Size(80, 23);
            this.txtHora.PlaceholderText = "09:00";

            // lblEstado
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblEstado.Location = new System.Drawing.Point(285, 145);
            this.lblEstado.Text = "Estado *";

            // cmbEstado
            this.cmbEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbEstado.Items.AddRange(new object[] { "PENDIENTE", "ATENDIDA", "CANCELADA" });
            this.cmbEstado.Location = new System.Drawing.Point(285, 162);
            this.cmbEstado.Size = new System.Drawing.Size(115, 23);
            this.cmbEstado.SelectedIndex = 0;

            // lblMotivo
            this.lblMotivo.AutoSize = true;
            this.lblMotivo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMotivo.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblMotivo.Location = new System.Drawing.Point(15, 198);
            this.lblMotivo.Text = "Motivo";

            // txtMotivo
            this.txtMotivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMotivo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMotivo.Location = new System.Drawing.Point(15, 215);
            this.txtMotivo.MaxLength = 200;
            this.txtMotivo.Multiline = true;
            this.txtMotivo.Size = new System.Drawing.Size(385, 55);

            // lblNotas
            this.lblNotas.AutoSize = true;
            this.lblNotas.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNotas.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblNotas.Location = new System.Drawing.Point(15, 280);
            this.lblNotas.Text = "Notas clínicas";

            // txtNotas
            this.txtNotas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNotas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNotas.Location = new System.Drawing.Point(15, 297);
            this.txtNotas.MaxLength = 500;
            this.txtNotas.Multiline = true;
            this.txtNotas.Size = new System.Drawing.Size(385, 70);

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
            this.btnEliminar.Text = "Cancelar Cita";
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

            // FormCitas
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 255);
            this.ClientSize = new System.Drawing.Size(1100, 600);
            this.Controls.Add(this.dgvCitas);
            this.Controls.Add(this.panelDetalle);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelTop);
            this.Name = "FormCitas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Citas — Sistema Hospitalario";

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCitas)).EndInit();
            this.panelDetalle.ResumeLayout(false);
            this.panelDetalle.PerformLayout();
            this.panelBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Panel panelFiltros;
        private System.Windows.Forms.Label lblFiltroFechaDesde;
        private System.Windows.Forms.DateTimePicker dtpFiltroDesde;
        private System.Windows.Forms.Label lblFiltroFechaHasta;
        private System.Windows.Forms.DateTimePicker dtpFiltroHasta;
        private System.Windows.Forms.Label lblFiltroEstado;
        private System.Windows.Forms.ComboBox cmbFiltroEstado;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.DataGridView dgvCitas;
        private System.Windows.Forms.Panel panelDetalle;
        private System.Windows.Forms.Label lblDetalleTitulo;
        private System.Windows.Forms.Label lblPaciente;
        private System.Windows.Forms.ComboBox cmbPaciente;
        private System.Windows.Forms.Label lblMedico;
        private System.Windows.Forms.ComboBox cmbMedico;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblHora;
        private System.Windows.Forms.TextBox txtHora;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.ComboBox cmbEstado;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.TextBox txtMotivo;
        private System.Windows.Forms.Label lblNotas;
        private System.Windows.Forms.TextBox txtNotas;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCancelar;
    }
}