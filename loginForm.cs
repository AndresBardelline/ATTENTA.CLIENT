using System;
using System.Windows.Forms;
using ATTENTA.CLIENT.Services; // este using va arriba

namespace ATTENTA.CLIENT
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            var authService = new AuthService();

            bool success = await authService.Login(
                txtUsername.Text,
                txtPassword.Text
            );

           

            if (success)
            {
                MessageBox.Show("Login correcto");

                this.Hide();

                MenuForm menu = new MenuForm();
                menu.ShowDialog();

                this.Close();
            }
            else
            {
                MessageBox.Show("Credenciales incorrectas");
            }
        }

        private void txtUsername_Click(object sender, EventArgs e)
        {

        }
    }
}