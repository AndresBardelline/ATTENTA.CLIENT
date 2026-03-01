namespace ATTENTA.CLIENT
{
    partial class FacturasForm
    {
        private System.ComponentModel.IContainer components = null;

        // Controles
        private System.Windows.Forms.ListBox lstFacturas;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.TextBox txtDetalle;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnVolver;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            btnVolver = new Button();
            lstFacturas = new ListBox();
            txtNumero = new TextBox();
            txtCliente = new TextBox();
            txtDetalle = new TextBox();
            dtpFecha = new DateTimePicker();
            txtTotal = new TextBox();
            btnGuardar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            SuspendLayout();
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(20, 4);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(100, 23);
            btnVolver.TabIndex = 0;
            btnVolver.Text = "Volver";
            btnVolver.Click += btnVolver_Click;
            // 
            // lstFacturas
            // 
            lstFacturas.FormattingEnabled = true;
            lstFacturas.Location = new Point(350, 20);
            lstFacturas.Name = "lstFacturas";
            lstFacturas.Size = new Size(400, 334);
            lstFacturas.TabIndex = 1;
            lstFacturas.SelectedIndexChanged += lstFacturas_SelectedIndexChanged;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(20, 40);
            txtNumero.Name = "txtNumero";
            txtNumero.PlaceholderText = "Número de Factura";
            txtNumero.Size = new Size(300, 23);
            txtNumero.TabIndex = 2;
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(20, 80);
            txtCliente.Name = "txtCliente";
            txtCliente.PlaceholderText = "Cliente";
            txtCliente.Size = new Size(300, 23);
            txtCliente.TabIndex = 3;
            // 
            // txtDetalle
            // 
            txtDetalle.Location = new Point(20, 120);
            txtDetalle.Multiline = true;
            txtDetalle.Name = "txtDetalle";
            txtDetalle.PlaceholderText = "Detalle de productos/servicios";
            txtDetalle.Size = new Size(300, 100);
            txtDetalle.TabIndex = 4;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(20, 240);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(300, 23);
            dtpFecha.TabIndex = 5;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(20, 280);
            txtTotal.Name = "txtTotal";
            txtTotal.PlaceholderText = "Total";
            txtTotal.Size = new Size(300, 23);
            txtTotal.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(20, 320);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(90, 30);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(130, 320);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(90, 30);
            btnActualizar.TabIndex = 8;
            btnActualizar.Text = "Actualizar";
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(240, 320);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(90, 30);
            btnEliminar.TabIndex = 9;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += btnEliminar_Click;
            // 
            // FacturasForm
            // 
            ClientSize = new Size(780, 400);
            Controls.Add(btnVolver);
            Controls.Add(lstFacturas);
            Controls.Add(txtNumero);
            Controls.Add(txtCliente);
            Controls.Add(txtDetalle);
            Controls.Add(dtpFecha);
            Controls.Add(txtTotal);
            Controls.Add(btnGuardar);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Name = "FacturasForm";
            Text = "Gestión de Facturas";
            Load += FacturasForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}