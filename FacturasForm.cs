using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATTENTA.CLIENT
{
    public partial class FacturasForm : Form
    {
        private FacturasService service = new FacturasService();

        public FacturasForm()
        {
            InitializeComponent();
        }

        private async void FacturasForm_Load(object sender, EventArgs e)
        {
            await CargarFacturas();
        }
        private void btnVolver_Click(object sender, EventArgs e)
        {
            MenuForm menu = new MenuForm();
            menu.Show();
            this.Close(); // Cierra Facturas
        }
        private async Task CargarFacturas()
        {
            var lista = await service.ObtenerFacturas();
            lstFacturas.Items.Clear();
            foreach (var f in lista)
                lstFacturas.Items.Add(f);
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            var factura = new Factura
            {
                NumeroFactura = txtNumero.Text,
                Cliente = txtCliente.Text,
                Detalle = txtDetalle.Text,
                Fecha = dtpFecha.Value,
                Total = decimal.TryParse(txtTotal.Text, out decimal t) ? t : 0
            };

            if (await service.CrearFactura(factura))
            {
                MessageBox.Show("Factura guardada ✅");
                LimpiarCampos();
                await CargarFacturas();
            }
            else
            {
                MessageBox.Show("Error al guardar ❌");
            }
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            if (lstFacturas.SelectedItem is not Factura f) return;

            f.NumeroFactura = txtNumero.Text;
            f.Cliente = txtCliente.Text;
            f.Detalle = txtDetalle.Text;
            f.Fecha = dtpFecha.Value;
            f.Total = decimal.TryParse(txtTotal.Text, out decimal t) ? t : 0;

            if (await service.ActualizarFactura(f))
            {
                MessageBox.Show("Factura actualizada ✅");
                await CargarFacturas();
            }
            else
            {
                MessageBox.Show("Error al actualizar ❌");
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstFacturas.SelectedItem is not Factura f) return;

            var confirm = MessageBox.Show("¿Eliminar factura?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                if (await service.EliminarFactura(f.Id))
                {
                    MessageBox.Show("Factura eliminada 🗑");
                    LimpiarCampos();
                    await CargarFacturas();
                }
            }
        }

        private void lstFacturas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstFacturas.SelectedItem is not Factura f) return;

            txtNumero.Text = f.NumeroFactura;
            txtCliente.Text = f.Cliente;
            txtDetalle.Text = f.Detalle;
            dtpFecha.Value = f.Fecha;
            txtTotal.Text = f.Total.ToString();
        }

        private void LimpiarCampos()
        {
            txtNumero.Clear();
            txtCliente.Clear();
            txtDetalle.Clear();
            dtpFecha.Value = DateTime.Now;
            txtTotal.Clear();
        }
    }
}