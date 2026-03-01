namespace ATTENTA.CLIENT
{
    partial class CitasForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblTratamiento;
        private System.Windows.Forms.Label lblFecha;

        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.TextBox txtTratamiento;

        private System.Windows.Forms.DateTimePicker dtpFecha;

        private System.Windows.Forms.ListBox lstCitas;

        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnVolver;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNombres = new System.Windows.Forms.Label();
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblTratamiento = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();

            this.txtNombres = new System.Windows.Forms.TextBox();
            this.txtCedula = new System.Windows.Forms.TextBox();
            this.txtTratamiento = new System.Windows.Forms.TextBox();

            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.lstCitas = new System.Windows.Forms.ListBox();

            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnVolver = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // ===== Labels =====
            this.lblNombres.Text = "Nombres:";
            this.lblNombres.Location = new System.Drawing.Point(20, 20);

            this.lblCedula.Text = "Cédula:";
            this.lblCedula.Location = new System.Drawing.Point(20, 60);

            this.lblTratamiento.Text = "Tratamiento:";
            this.lblTratamiento.Location = new System.Drawing.Point(20, 100);

            this.lblFecha.Text = "Fecha y Hora:";
            this.lblFecha.Location = new System.Drawing.Point(20, 140);

            // ===== TextBoxes =====
            this.txtNombres.Location = new System.Drawing.Point(130, 20);
            this.txtNombres.Size = new System.Drawing.Size(220, 23);

            this.txtCedula.Location = new System.Drawing.Point(130, 60);
            this.txtCedula.Size = new System.Drawing.Size(220, 23);

            this.txtTratamiento.Location = new System.Drawing.Point(130, 100);
            this.txtTratamiento.Size = new System.Drawing.Size(220, 23);

            // ===== DateTimePicker =====
            this.dtpFecha.Location = new System.Drawing.Point(130, 140);
            this.dtpFecha.Size = new System.Drawing.Size(220, 23);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFecha.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpFecha.ShowUpDown = true;

            // ===== ListBox =====
            this.lstCitas.Location = new System.Drawing.Point(20, 200);
            this.lstCitas.Size = new System.Drawing.Size(500, 150);
            this.lstCitas.SelectedIndexChanged +=
                new System.EventHandler(this.lstCitas_SelectedIndexChanged);

            // ===== Botones =====
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Location = new System.Drawing.Point(380, 20);
            this.btnGuardar.Size = new System.Drawing.Size(100, 30);
            this.btnGuardar.Click +=
                new System.EventHandler(this.btnGuardar_Click);

            this.btnEditar.Text = "Editar";
            this.btnEditar.Location = new System.Drawing.Point(380, 60);
            this.btnEditar.Size = new System.Drawing.Size(100, 30);
            this.btnEditar.Click +=
                new System.EventHandler(this.btnEditar_Click);

            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.Location = new System.Drawing.Point(380, 100);
            this.btnActualizar.Size = new System.Drawing.Size(100, 30);
            this.btnActualizar.Click +=
                new System.EventHandler(this.btnActualizar_Click);

            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Location = new System.Drawing.Point(380, 140);
            this.btnEliminar.Size = new System.Drawing.Size(100, 30);
            this.btnEliminar.Click +=
                new System.EventHandler(this.btnEliminar_Click);

            // ===== Botón Volver =====
            this.btnVolver.Text = "← Volver";
            this.btnVolver.Location = new System.Drawing.Point(20, 370);
            this.btnVolver.Size = new System.Drawing.Size(100, 30);
            this.btnVolver.Click +=
                new System.EventHandler(this.btnVolver_Click);

            // ===== Form =====
            this.ClientSize = new System.Drawing.Size(560, 420);

            this.Controls.Add(this.lblNombres);
            this.Controls.Add(this.lblCedula);
            this.Controls.Add(this.lblTratamiento);
            this.Controls.Add(this.lblFecha);

            this.Controls.Add(this.txtNombres);
            this.Controls.Add(this.txtCedula);
            this.Controls.Add(this.txtTratamiento);

            this.Controls.Add(this.dtpFecha);
            this.Controls.Add(this.lstCitas);

            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnVolver);

            this.Text = "Gestión de Citas";
            this.Load += new System.EventHandler(this.CitasForm_Load);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}