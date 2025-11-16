using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VeterinariaApp.Vistas_Forms;

namespace VeterinariaApp
{
    public partial class MainMenu : Form
    {
        string tipoUsuario;
        public MainMenu(string tipo)
        {
            InitializeComponent();

            tipoUsuario = tipo;
            
            
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            lbltipo.Text = "Modo: " + tipoUsuario;
            OcultarOpcionesSegunUsuario();


        }

        private void OcultarOpcionesSegunUsuario()
        {
            if (tipoUsuario == "Veterinario")
            {
                // Ocultar botones dentro de panel1
                btnUsuarios.Visible = false;
                btnProductos.Visible = false;

                // Esto fuerza al panel a recalcular el layout
                panel1.PerformLayout();
                panel1.Refresh();
            }
        }

       

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new CrudUsuarios());
        }


        //metodo para cargar las vistas en el formulario principal para que no se vea feo 

        private void AbrirFormulario(Form formulario)
        {
            // Limpia el panel antes de cargar el nuevo formulario
            panelContenedor.Controls.Clear();

            // Configura el formulario hijo
            formulario.TopLevel = false;
            formulario.FormBorderStyle = FormBorderStyle.None;
            formulario.Dock = DockStyle.Fill;

            // Agrega al panel y muestra
            panelContenedor.Controls.Add(formulario);
            formulario.Show();
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new CrudClientes());
        }

        private void btnMascotas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new CrudMascotas());
        }

        private void btnCitas_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new CrudCitas());
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new CrudProductos());
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new CrudVentas());
        }
    
    }
}
