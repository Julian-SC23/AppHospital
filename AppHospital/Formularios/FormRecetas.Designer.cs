namespace AppHospital.Formularios
{
    partial class FormRecetas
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
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.dgvRecetas = new System.Windows.Forms.DataGridView();
            this.panelDetalle = new System.Windows.Forms.Panel();
            this.lblDetalleTitulo = new System.Windows.Forms.Label();
            this.lblCita = new System.Windows.Forms.Label();
            this.cmbCita = new System.Windows.Forms.ComboBox();
            this.lblFechaReceta = new System.Windows.Forms.Label();
            this.dtpFechaReceta = new System.Windows.Forms.DateTimePicker();
            this.lblDiagnostico = new System.Windows.Forms.Label();
            this.txtDiagnostico = new System.Windows.Forms.TextBox();
            this.lblMedicamento = new System.Windows.Forms.Label();
            this.txtMedicamento = new System.Windows.Forms.TextBox();
            this.lblDosis = new System.Windows.Forms.Label();
            this.txtDosis = new System.Windows.Forms.TextBox();
            this.lblIndicaciones = new System.Windows.Forms.Label();
            this.txtIndicaciones = new System.Windows.Forms.TextBox();
            this.panelBotones = new System.Windows.Forms.Panel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();

            this.panelTop.SuspendLayout();
            this.panelFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecetas)).BeginInit();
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
            this.lblTitulo.Text = "Gestión de Recetas";

            // panelFiltros
            this.panelFiltros.BackColor = System.Drawing.Color.FromArgb(227, 242, 253);
            this.panelFiltros.Controls.Add(this.lblBuscar);
            this.panelFiltros.Controls.Add(this.txtBuscar);
            this.panelFiltros.Controls.Add(this.btnBuscar);
            this.panelFiltros.Controls.Add(this.btnNuevo);
            this.panelFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFiltros.Location = new System.Drawing.Point(0, 55);
            this.panelFiltros.Size = new System.Drawing.Size(1100, 55);

            // lblBuscar
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBuscar.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblBuscar.Location = new System.Drawing.Point(12, 18);
            this.lblBuscar.Text = "Buscar paciente / diagnóstico:";

            // txtBuscar
            this.txtBuscar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBuscar.Location = new System.Drawing.Point(210, 15);
            this.txtBuscar.Size = new System.Drawing.Size(230, 23);

            // btnBuscar
            this.btnBuscar.BackColor = System.Drawing.Color.FromArgb(25, 118, 210);
            this.btnBuscar.FlatAppearance.BorderSize = 0;
            this.btnBuscar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnBuscar.ForeColor = System.Drawing.Color.White;
            this.btnBuscar.Location = new System.Drawing.Point(455, 13);
            this.btnBuscar.Size = new System.Drawing.Size(90, 28);
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand;

            // btnNuevo
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(2, 136, 209);
            this.btnNuevo.FlatAppearance.BorderSize = 0;
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnNuevo.ForeColor = System.Drawing.Color.White;
            this.btnNuevo.Location = new System.Drawing.Point(558, 13);
            this.btnNuevo.Size = new System.Drawing.Size(110, 28);
            this.btnNuevo.Text = "+ Nueva Receta";
            this.btnNuevo.Cursor = System.Windows.Forms.Cursors.Hand;

            // dgvRecetas
            this.dgvRecetas.AllowUserToAddRows = false;
            this.dgvRecetas.AllowUserToDeleteRows = false;
            this.dgvRecetas.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecetas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecetas.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.dgvRecetas.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvRecetas.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvRecetas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecetas.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvRecetas.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(187, 222, 251);
            this.dgvRecetas.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvRecetas.GridColor = System.Drawing.Color.FromArgb(207, 226, 255);
            this.dgvRecetas.Location = new System.Drawing.Point(0, 110);
            this.dgvRecetas.MultiSelect = false;
            this.dgvRecetas.ReadOnly = true;
            this.dgvRecetas.RowHeadersVisible = false;
            this.dgvRecetas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecetas.Size = new System.Drawing.Size(660, 490);

            // panelDetalle
            this.panelDetalle.BackColor = System.Drawing.Color.White;
            this.panelDetalle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDetalle.Controls.Add(this.lblDetalleTitulo);
            this.panelDetalle.Controls.Add(this.lblCita);
            this.panelDetalle.Controls.Add(this.cmbCita);
            this.panelDetalle.Controls.Add(this.lblFechaReceta);
            this.panelDetalle.Controls.Add(this.dtpFechaReceta);
            this.panelDetalle.Controls.Add(this.lblDiagnostico);
            this.panelDetalle.Controls.Add(this.txtDiagnostico);
            this.panelDetalle.Controls.Add(this.lblMedicamento);
            this.panelDetalle.Controls.Add(this.txtMedicamento);
            this.panelDetalle.Controls.Add(this.lblDosis);
            this.panelDetalle.Controls.Add(this.txtDosis);
            this.panelDetalle.Controls.Add(this.lblIndicaciones);
            this.panelDetalle.Controls.Add(this.txtIndicaciones);
            this.panelDetalle.Controls.Add(this.panelBotones);
            this.panelDetalle.Location = new System.Drawing.Point(670, 110);
            this.panelDetalle.Size = new System.Drawing.Size(415, 490);

            // lblDetalleTitulo
            this.lblDetalleTitulo.BackColor = System.Drawing.Color.FromArgb(227, 242, 253);
            this.lblDetalleTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetalleTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDetalleTitulo.ForeColor = System.Drawing.Color.FromArgb(13, 71, 161);
            this.lblDetalleTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblDetalleTitulo.Size = new System.Drawing.Size(413, 32);
            this.lblDetalleTitulo.Text = "  Detalle de la Receta";
            this.lblDetalleTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // lblCita
            this.lblCita.AutoSize = true;
            this.lblCita.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCita.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblCita.Location = new System.Drawing.Point(15, 45);
            this.lblCita.Text = "Cita asociada *";

            // cmbCita
            this.cmbCita.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCita.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCita.Location = new System.Drawing.Point(15, 62);
            this.cmbCita.Size = new System.Drawing.Size(385, 23);

            // lblFechaReceta
            this.lblFechaReceta.AutoSize = true;
            this.lblFechaReceta.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFechaReceta.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblFechaReceta.Location = new System.Drawing.Point(15, 95);
            this.lblFechaReceta.Text = "Fecha de receta";

            // dtpFechaReceta
            this.dtpFechaReceta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFechaReceta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaReceta.Location = new System.Drawing.Point(15, 112);
            this.dtpFechaReceta.Size = new System.Drawing.Size(155, 23);

            // lblDiagnostico
            this.lblDiagnostico.AutoSize = true;
            this.lblDiagnostico.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDiagnostico.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblDiagnostico.Location = new System.Drawing.Point(15, 145);
            this.lblDiagnostico.Text = "Diagnóstico *";

            // txtDiagnostico
            this.txtDiagnostico.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiagnostico.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDiagnostico.Location = new System.Drawing.Point(15, 162);
            this.txtDiagnostico.MaxLength = 300;
            this.txtDiagnostico.Multiline = true;
            this.txtDiagnostico.Size = new System.Drawing.Size(385, 55);

            // lblMedicamento
            this.lblMedicamento.AutoSize = true;
            this.lblMedicamento.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMedicamento.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblMedicamento.Location = new System.Drawing.Point(15, 225);
            this.lblMedicamento.Text = "Medicamento(s) *";

            // txtMedicamento
            this.txtMedicamento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMedicamento.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMedicamento.Location = new System.Drawing.Point(15, 242);
            this.txtMedicamento.MaxLength = 300;
            this.txtMedicamento.Multiline = true;
            this.txtMedicamento.Size = new System.Drawing.Size(385, 45);

            // lblDosis
            this.lblDosis.AutoSize = true;
            this.lblDosis.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDosis.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblDosis.Location = new System.Drawing.Point(15, 295);
            this.lblDosis.Text = "Dosis";

            // txtDosis
            this.txtDosis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDosis.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDosis.Location = new System.Drawing.Point(15, 312);
            this.txtDosis.MaxLength = 200;
            this.txtDosis.Size = new System.Drawing.Size(385, 23);

            // lblIndicaciones
            this.lblIndicaciones.AutoSize = true;
            this.lblIndicaciones.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIndicaciones.ForeColor = System.Drawing.Color.FromArgb(55, 71, 79);
            this.lblIndicaciones.Location = new System.Drawing.Point(15, 345);
            this.lblIndicaciones.Text = "Indicaciones";

            // txtIndicaciones
            this.txtIndicaciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndicaciones.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtIndicaciones.Location = new System.Drawing.Point(15, 362);
            this.txtIndicaciones.MaxLength = 500;
            this.txtIndicaciones.Multiline = true;
            this.txtIndicaciones.Size = new System.Drawing.Size(385, 50);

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

            // FormRecetas
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 255);
            this.ClientSize = new System.Drawing.Size(1100, 610);
            this.Controls.Add(this.dgvRecetas);
            this.Controls.Add(this.panelDetalle);
            this.Controls.Add(this.panelFiltros);
            this.Controls.Add(this.panelTop);
            this.Name = "FormRecetas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Recetas — Sistema Hospitalario";

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelFiltros.ResumeLayout(false);
            this.panelFiltros.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecetas)).EndInit();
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
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.DataGridView dgvRecetas;
        private System.Windows.Forms.Panel panelDetalle;
        private System.Windows.Forms.Label lblDetalleTitulo;
        private System.Windows.Forms.Label lblCita;
        private System.Windows.Forms.ComboBox cmbCita;
        private System.Windows.Forms.Label lblFechaReceta;
        private System.Windows.Forms.DateTimePicker dtpFechaReceta;
        private System.Windows.Forms.Label lblDiagnostico;
        private System.Windows.Forms.TextBox txtDiagnostico;
        private System.Windows.Forms.Label lblMedicamento;
        private System.Windows.Forms.TextBox txtMedicamento;
        private System.Windows.Forms.Label lblDosis;
        private System.Windows.Forms.TextBox txtDosis;
        private System.Windows.Forms.Label lblIndicaciones;
        private System.Windows.Forms.TextBox txtIndicaciones;
        private System.Windows.Forms.Panel panelBotones;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnCancelar;
    }
}