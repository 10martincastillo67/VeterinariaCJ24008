using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VeterinariaApp.DB;

namespace VeterinariaApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogearse_Click(object sender, EventArgs e)
        {
            //validaciones de Login campos no nulos
            //Campos vacíos

            string usuario = txtUser.Text.Trim();
            string contrasena = txtPassword.Text.Trim();
            if (string.IsNullOrWhiteSpace(usuario))
            {
                MessageBox.Show("Ingrese un usuario.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUser.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Ingrese una contraseña.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }




            using (var con = ConexionBD.ObtenerConexion())
            {
                string query = "SELECT * FROM usuarios WHERE NombreUsuario=@user AND Contrasena=@pass";
                MySqlCommand cmd = new MySqlCommand(query, con);
                Console.WriteLine(usuario, contrasena);
                cmd.Parameters.AddWithValue("@user", usuario);
                cmd.Parameters.AddWithValue("@pass", contrasena);

                MySqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    string tipo = dr.GetString("TipoUsuario");
                    MessageBox.Show($"Bienvenido {usuario} ({tipo})");


                    // Abrir el menú principal
                    MainMenu menu = new MainMenu(tipo);
                    menu.Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
        }
    }
}
