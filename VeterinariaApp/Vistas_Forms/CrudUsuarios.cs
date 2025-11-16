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

namespace VeterinariaApp.Vistas_Forms
{
    public partial class CrudUsuarios : Form
    {

        
        public CrudUsuarios()
        {
            InitializeComponent();
        }

        private void CrudUsuarios_Load(object sender, EventArgs e)
        {
            CargarClientes();
            AgregarColumnasDeAccion();
        }
        //metodo para cargar datos al datagridview que es como una tabla
        public void CargarClientes()
        {
            // Ajustes visuales
            dvgTablaUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgTablaUser.ReadOnly = true;
            dvgTablaUser.DataSource = UsuarioDAL.Listar();
        }


        private void AgregarColumnasDeAccion()
        {
            // Verifica que no se hayan agregado ya
            if (!dvgTablaUser.Columns.Contains("btnEditar"))
            {
                // Botón Editar
                DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn();
                btnEditar.Name = "btnEditar";
                btnEditar.HeaderText = "Actualizar";
                btnEditar.Text = "Editar";
                btnEditar.UseColumnTextForButtonValue = true;
                dvgTablaUser.Columns.Add(btnEditar);
            }

            if (!dvgTablaUser.Columns.Contains("btnEliminar"))
            {
                // Botón Eliminar
                DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
                btnEliminar.Name = "btnEliminar";
                btnEliminar.HeaderText = "Eliminar";
                btnEliminar.Text = "Eliminar";
                btnEliminar.UseColumnTextForButtonValue = true;
                dvgTablaUser.Columns.Add(btnEliminar);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrAgregarUsuario formulario = new FrAgregarUsuario();
            formulario.ShowDialog();
        }

        private void dvgTablaUser_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica cllick en el boton editar
            if (e.RowIndex >= 0 && dvgTablaUser.Columns[e.ColumnIndex].Name == "btnEditar")
            {
                // Captura los datos de la fila seleccionada
                DataGridViewRow fila = dvgTablaUser.Rows[e.RowIndex];

                int IdUsuario = Convert.ToInt32(fila.Cells["IdUsuario"].Value);
                string NombreUsuario = fila.Cells["NombreUsuario"].Value.ToString();
                string Contrasena = fila.Cells["Contrasena"].Value.ToString();
                string TipoUsuario = fila.Cells["TipoUsuario"].Value.ToString();
              
                // Puedes pasarlos a un nuevo formulario de edición
                FrmEditarCliente editar = new FrmEditarCliente(IdUsuario, NombreUsuario, Contrasena, TipoUsuario);
                editar.ShowDialog();

                // Recargar datos después de editar
                CargarClientes();
            }
            // Verifica cllick en el boton eliminar
            if (e.RowIndex >= 0 && dvgTablaUser.Columns[e.ColumnIndex].Name == "btnEliminar") {

                // Captura los datos de la fila seleccionada
                DataGridViewRow fila = dvgTablaUser.Rows[e.RowIndex];

                int IdUsuario = Convert.ToInt32(fila.Cells["IdUsuario"].Value);
                //pasamos el Id a una funcion para manejarlo mejor y mas limpio
                EliminarUsuario(IdUsuario);
            }
        }

        private void EliminarUsuario(int id)
        {
            //aqui hay de ver la parte que si eliminamos al usuario no se borren los demas datos relacion al usuario o mejor 
            //agremos un campo de estado de activo y desactivado para no eliminar por que no es buena practica eliminar

            // Mostrar un MessageBox de confirmación
            DialogResult resultado = MessageBox.Show(
                "¿Estás seguro de que quieres eliminar este usuario?", // Mensaje
                "Confirmar eliminación", // Título de la ventana
                MessageBoxButtons.YesNo, // Botones de Yes (Sí) y No
                MessageBoxIcon.Question, // Icono de pregunta
                MessageBoxDefaultButton.Button2); // Botón predeterminado (No)

            // Comprobar la respuesta del usuario
            if (resultado == DialogResult.Yes)
            {
                // Si el usuario seleccionó "Sí", proceder con la eliminación
                UsuarioDAL.Eliminar(id);
                MessageBox.Show("¡Usuario eliminado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarClientes();
            }
            else
            {
                // Si el usuario seleccionó "No", no hacer nada
                MessageBox.Show("El usuario no fue eliminado.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

    }
}
