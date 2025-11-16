using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VeterinariaApp.DAL;
using VeterinariaApp.Modelos;

namespace VeterinariaApp.Vistas_Forms
{
    public partial class FrmEditarCliente : Form
    {
        public FrmEditarCliente(int IdUsuario, string NombreUsuario, string Contrasena, string TipoUsuario)
        {
            InitializeComponent();

            txtId.Text = IdUsuario.ToString();
            txtNombre.Text = NombreUsuario;
            txtPassword.Text = Contrasena;
            cmbTipoUsuario.SelectedItem = TipoUsuario;

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            ActualizarUsuario();
        }

        private void ActualizarUsuario()
        {
            //creacion de un objecto con las variables que pasaremos nuestra base ya limpias aqui se puede validar los campos todavia  esto es de manera basica
            Usuario u = new Usuario()
            {
                IdUsuario = Convert.ToInt32(txtId.Text),
                NombreUsuario = txtNombre.Text.Trim(),
                Contrasena = txtPassword.Text.Trim(),
                TipoUsuario = cmbTipoUsuario.Text.Trim()
            };

            string error = ValidarUsuario(u);
            if (error != null)
            {
                MessageBox.Show(error, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            UsuarioDAL.Actualizar(u);
            MessageBox.Show("Usuario Actualizado correctamente");

            CrudUsuarios crudUsuarios = new CrudUsuarios();
            crudUsuarios.CargarClientes();
            this.Close();


        }


        //Metodo de validaciones de Usuario
        public static string ValidarUsuario(Usuario u)
        {
            // 1. Campos vacíos
            if (string.IsNullOrWhiteSpace(u.NombreUsuario))
                return "El nombre de usuario no puede estar vacío.";

            if (string.IsNullOrWhiteSpace(u.Contrasena))
                return "La contraseña no puede estar vacía.";

            if (string.IsNullOrWhiteSpace(u.TipoUsuario))
                return "Debe seleccionar un tipo de usuario.";

            // Solo letras, ñ/Ñ y espacios paara campo Nombre usuaario
            foreach (char c in u.NombreUsuario)
            {
                int ascii = (int)c;

                bool esLetraMayus = ascii >= 65 && ascii <= 90;    // A-Z
                bool esLetraMinus = ascii >= 97 && ascii <= 122;   // a-z
                bool esEnieMinus = ascii == 241;   // ñ
                bool esEnieMayus = ascii == 209;   // Ñ
                bool esEspacio = ascii == 32;    // espacio

                if (!esLetraMayus && !esLetraMinus && !esEnieMinus && !esEnieMayus && !esEspacio)
                {
                    return "El nombre solo puede contener letras, espacios.";
                }
            }

            return null;
        }

    }
}
