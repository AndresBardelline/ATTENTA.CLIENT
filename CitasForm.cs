using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATTENTA.CLIENT
{
    public partial class CitasForm : Form
    {
        private CitasService citasService = new CitasService();
       

        public CitasForm()
        {
            InitializeComponent();
        }
        private void btnVolver_Click(object sender, EventArgs e)
        {
            MenuForm menu = new MenuForm();
            menu.Show();
            this.Close();
        }
        private async void CitasForm_Load(object sender, EventArgs e)
        {
            await CargarCitas();
        }

        // 🔹 Cargar citas en ListBox
        private async Task CargarCitas()
        {
            var lista = await citasService.ObtenerCitas();

            lstCitas.Items.Clear();

            foreach (var cita in lista)
            {
                lstCitas.Items.Add(cita);
      
            }
        }

        // 🔹 Guardar
        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            var cita = new Cita
            {
                Nombres = txtNombres.Text,
                Cedula = txtCedula.Text,
                Tratamiento = txtTratamiento.Text,
                FechaHora = dtpFecha.Value
            };

            bool resultado = await citasService.CrearCita(cita);

            if (resultado)
            {
                MessageBox.Show("Cita guardada correctamente 🔥");
                LimpiarCampos();
                await CargarCitas();
            }
            else
            {
                MessageBox.Show("Error al guardar ❌");
            }
        }

        private void lstCitas_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstCitas.SelectedItem is not Cita cita)
                return;

            txtNombres.Text = cita.Nombres ?? "";
            txtCedula.Text = cita.Cedula ?? "";
            txtTratamiento.Text = cita.Tratamiento ?? "";
            dtpFecha.Value = cita.FechaHora;
        }

        // 🔹 Botón Editar (solo habilita actualización)
        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (lstCitas.SelectedItem is not Cita)
            {
                MessageBox.Show("Seleccione una cita primero");
                return;
            }

            MessageBox.Show("Ahora puede modificar los datos y presionar Actualizar ✏");
        }

        private async void btnActualizar_Click(object sender, EventArgs e)
        {
            if (lstCitas.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una cita primero");
                return;
            }

            var citaSeleccionada = (Cita)lstCitas.Items[lstCitas.SelectedIndex];

            // Actualizar datos con los campos
            citaSeleccionada.Nombres = txtNombres.Text;
            citaSeleccionada.Cedula = txtCedula.Text;
            citaSeleccionada.Tratamiento = txtTratamiento.Text;
            citaSeleccionada.FechaHora = dtpFecha.Value;

            bool resultado = await citasService.ActualizarCita(citaSeleccionada);

            if (resultado)
            {
                MessageBox.Show("Cita actualizada correctamente ✅");

                // 🔹 Limpieza y refresco de la lista
                LimpiarCampos();
                lstCitas.SelectedIndex = -1;
                await CargarCitas(); // Aquí se recarga correctamente
            }
            else
            {
                MessageBox.Show("Error al actualizar ❌");
            }
        }

        // 🔹 Eliminar
        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lstCitas.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una cita primero");
                return;
            }

            var citaSeleccionada = (Cita)lstCitas.Items[lstCitas.SelectedIndex];

            var confirmar = MessageBox.Show(
                "¿Está seguro de eliminar esta cita?",
                "Confirmar",
                MessageBoxButtons.YesNo);

            if (confirmar == DialogResult.Yes)
            {
                bool resultado = await citasService.EliminarCita(citaSeleccionada.Id);

                if (resultado)
                {
                    MessageBox.Show("Cita eliminada correctamente 🗑");
                    LimpiarCampos();
                    await CargarCitas();
                }
                else
                {
                    MessageBox.Show("Error al eliminar ❌");
                }
            }
        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }
        private void label1_Click(object sender, EventArgs e)
        {
        }
        private void LimpiarCampos()
        {
            txtNombres.Clear();
            txtCedula.Clear();
            txtTratamiento.Clear();
            dtpFecha.Value = DateTime.Now;
        }
    }
}