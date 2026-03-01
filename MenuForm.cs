using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ATTENTA.CLIENT
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void btnCitas_Click(object sender, EventArgs e)
        {
            CitasForm citas = new CitasForm();
            citas.ShowDialog();
        }

        private void btnFacturacion_Click(object sender, EventArgs e)
        {
            FacturasForm facturacion = new FacturasForm();
            facturacion.ShowDialog();
        }

        private void btnInventario_Click(object sender, EventArgs e)
        {
            InventarioForm inventario = new InventarioForm();
            inventario.ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            // Oculta el formulario de menú
            this.Hide();

            // Crea una nueva instancia del login
            loginForm login = new loginForm();
            login.ShowDialog();

            // Una vez que se cierre el login, cerramos también el menú
            this.Close();
        }
    }
    
}