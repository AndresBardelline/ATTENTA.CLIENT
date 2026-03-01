using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATTENTA.CLIENT
{
    public partial class InventarioForm : Form
    {
        private readonly CitasService _citasService;
        private readonly FacturasService _facturasService;

        public InventarioForm()
        {
            InitializeComponent();
            _citasService = new CitasService();
            _facturasService = new FacturasService();
        }

        private async void InventarioForm_Load(object sender, EventArgs e)
        {
            // Agregar los tipos al ComboBox
            cmbTipo.Items.Clear();
            cmbTipo.Items.Add("Citas");
            cmbTipo.Items.Add("Facturas");

            cmbTipo.SelectedIndex = 0; // Ahora sí se puede
            await CargarDatos();
        }

        private async Task CargarDatos()
        {
            if (cmbTipo.SelectedItem?.ToString() == "Citas")
            {
                dgvDatos.DataSource = await _citasService.ObtenerCitas();
            }
            else
            {
                dgvDatos.DataSource = await _facturasService.ObtenerFacturas();
            }
        }

        private async void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            await CargarDatos();
        }

        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedItem?.ToString() == "Citas")
            {
                CitasForm form = new CitasForm();
                if (form.ShowDialog() == DialogResult.OK)
                    await CargarDatos();
            }
            else
            {
                FacturasForm form = new FacturasForm();
                if (form.ShowDialog() == DialogResult.OK)
                    await CargarDatos();
            }
        }

        private async void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow?.DataBoundItem == null) return;

            MessageBox.Show("Para editar, abre el formulario de Citas o Facturas y modifica los datos allí.");
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow?.DataBoundItem == null) return;

            var result = MessageBox.Show("¿Deseas eliminar este registro?", "Confirmar", MessageBoxButtons.YesNo);
            if (result != DialogResult.Yes) return;

            if (cmbTipo.SelectedItem?.ToString() == "Citas")
            {
                var cita = dgvDatos.CurrentRow.DataBoundItem as Cita;
                if (cita != null)
                    await _citasService.EliminarCita(cita.Id);
            }
            else
            {
                var factura = dgvDatos.CurrentRow.DataBoundItem as Factura;
                if (factura != null)
                    await _facturasService.EliminarFactura(factura.Id);
            }

            await CargarDatos();
        }

        private void btnRegresarMenu_Click(object sender, EventArgs e)
        {
            this.Close(); // Vuelve al MenuForm
        }
    }
}