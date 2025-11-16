using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using VeterinariaApp.DAL;
using VeterinariaApp.Modelos;

namespace VeterinariaApp.Vistas_Forms
{
    public partial class CrudClientes : Form
    {
        public CrudClientes()
        {
            InitializeComponent();
        }
        private void CrudClientes_Load(object sender, EventArgs e)
        {
            
            CargarClientes();
            AgregarColumnasDeAccion();

        }


        private void AgregarColumnasDeAccion()
        {
            // Verifica que no se hayan agregado ya
            if (!dvgTablaCliente.Columns.Contains("btnEditar"))
            {
                // Botón Editar
                DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn();
                btnEditar.Name = "btnEditar";
                btnEditar.HeaderText = "Actualizar";
                btnEditar.Text = "Editar";
                btnEditar.UseColumnTextForButtonValue = true;
                dvgTablaCliente.Columns.Add(btnEditar);
            }

            if (!dvgTablaCliente.Columns.Contains("btnEliminar"))
            {
                // Botón Eliminar
                DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
                btnEliminar.Name = "btnEliminar";
                btnEliminar.HeaderText = "Eliminar";
                btnEliminar.Text = "Eliminar";
                btnEliminar.UseColumnTextForButtonValue = true;
                dvgTablaCliente.Columns.Add(btnEliminar);
            }
        }



        private void CargarClientes()
        {
            dvgTablaCliente.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgTablaCliente.ReadOnly = true;
            dvgTablaCliente.DataSource = ClienteDAL.Listar();
        }

        private void dvgTablaCliente_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica cllick en el boton editar
            if (e.RowIndex >= 0 && dvgTablaCliente.Columns[e.ColumnIndex].Name == "btnEditar")
            {
                // Captura los datos de la fila seleccionada
                DataGridViewRow fila = dvgTablaCliente.Rows[e.RowIndex];

                int IdCliente = Convert.ToInt32(fila.Cells["IdCliente"].Value);
                string Nombres = fila.Cells["Nombres"].Value.ToString();
                string Apellidos = fila.Cells["Apellidos"].Value.ToString();
                string Telefono = fila.Cells["Telefono"].Value.ToString();
                string Email = fila.Cells["Email"].Value.ToString();
                string Direccion = fila.Cells["Direccion"].Value.ToString();
                

                //pasamos los datos obtenidos hacia una funcion para manejarlos tambien se peude hacer aqui pero se ve muy saturado
                llenandoFormulario(IdCliente, Nombres, Apellidos, Telefono,Email,Direccion);                             
            }
            // Verifica cllick en el boton eliminar
            if (e.RowIndex >= 0 && dvgTablaCliente.Columns[e.ColumnIndex].Name == "btnEliminar")
            {

                // Captura los datos de la fila seleccionada
                DataGridViewRow fila = dvgTablaCliente.Rows[e.RowIndex];

                int IdCliente = Convert.ToInt32(fila.Cells["IdCliente"].Value);
                //pasamos el Id a una funcion para manejarlo mejor y mas limpio
                eliminarCliente(IdCliente);
            }
        }


        private void llenandoFormulario(int id,string nombre,string apellido , string telefono,string email , string direccion) {
            //llenado campos de la interfaz de cliente para actualizar 

            try {
                
                //llenando
                txtId.Text = Convert.ToString(id);
                txtNombre.Text = nombre;
                TxtApellido.Text = apellido;
                TxtTelefono.Text = telefono;
                TxtEmail.Text = email;
                TxtDireccion.Text = direccion;

                btnAgregarCliente.Visible = false;
                btnActualizarCliente.Visible = true;

            
            }catch (Exception e) { 
                Console.WriteLine(e.Message);
            }
            


        }

        private void limpiezaFormulario() {

            txtId.Clear();
            txtNombre.Clear();
            TxtApellido.Clear();
            TxtTelefono.Clear();
            TxtEmail.Clear();
            TxtDireccion.Clear();

            btnAgregarCliente.Visible=true;
            btnActualizarCliente.Visible = false;

        }


        //Mantenimientos CRUD

        //Agregar
        private void agregarCliente() {

            try
            {
                //Creamo un objecto tipo cliente
                Cliente c = new Cliente
                {
                    Nombres = txtNombre.Text.Trim(),
                    Apellidos = TxtApellido.Text.Trim(),
                    Telefono = TxtTelefono.Text.Trim(),
                    Email = TxtEmail.Text.Trim(),
                    Direccion = TxtDireccion.Text.Trim()
                };

                // VALIDACIÓN
                string error = ValidarCliente(c);

                if (error != null)
                {
                    MessageBox.Show(error, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //mandamos los datos a nuestro metodo para aregar en dal
                ClienteDAL.Agregar(c);
                MessageBox.Show("Cliente agregado correctamente");
                limpiezaFormulario();
                CargarClientes();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        //actualiazar
        private void actualizarCliente() {

            try {

                //Creamo un objecto tipo cliente
                Cliente c = new Cliente
                {
                    IdCliente =Convert.ToInt32(txtId.Text),
                    Nombres = txtNombre.Text.Trim(),
                    Apellidos = TxtApellido.Text.Trim(),
                    Telefono = TxtTelefono.Text.Trim(),
                    Email = TxtEmail.Text.Trim(),
                    Direccion = TxtDireccion.Text.Trim()
                };


                // VALIDACIÓN
                string error =ValidarCliente(c);

                if (error != null)
                {
                    MessageBox.Show(error, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; 
                }

                //mandamos los datos a nuestro metodo para actualziar en dal

                ClienteDAL.Actualizar(c);
                MessageBox.Show("Cliente actualizado correctamente");
                limpiezaFormulario();

                CargarClientes();



            } catch (Exception e) {
                
                Console.WriteLine(e.Message);
            }            
        }

        //eliminar
        private void eliminarCliente(int id) {

          //aqui pasa con el mismo caso del usuario con el estado

            // Mostrar un MessageBox de confirmación
            DialogResult resultado = MessageBox.Show(
                "¿Estás seguro de que quieres eliminar este cliente?", // Mensaje
                "Confirmar eliminación", // Título de la ventana
                MessageBoxButtons.YesNo, // Botones de Yes (Sí) y No
                MessageBoxIcon.Question, // Icono de pregunta
                MessageBoxDefaultButton.Button2); // Botón predeterminado (No)

            // Comprobar la respuesta del usuario
            if (resultado == DialogResult.Yes)
            {
                // Si el usuario seleccionó "Sí", proceder con la eliminación
                ClienteDAL.Eliminar(id);
                MessageBox.Show("¡Cliente eliminado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarClientes();
            }
            else
            {
                // Si el usuario seleccionó "No", no hacer nada
                MessageBox.Show("El Cliente no fue eliminado.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }



        }

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            agregarCliente();
        }

        private void btnActualizarCliente_Click(object sender, EventArgs e)
        {
            actualizarCliente();
        }




        public static string ValidarCliente(Cliente c)
        {
            //CAMPOS VACÍOS
            if (string.IsNullOrWhiteSpace(c.Nombres))
                return "El nombre no puede estar vacío.";

            if (string.IsNullOrWhiteSpace(c.Apellidos))
                return "El apellido no puede estar vacío.";

            if (string.IsNullOrWhiteSpace(c.Telefono))
                return "El teléfono no puede estar vacío.";

            if (string.IsNullOrWhiteSpace(c.Email))
                return "El correo electrónico no puede estar vacío.";

            if (string.IsNullOrWhiteSpace(c.Direccion))
                return "La dirección no puede estar vacía.";

            //VALIDACIÓN NOMBRE Y APELLIDO (Solo letras + espacio)
            if (!ValidarSoloLetras(c.Nombres))
                return "El nombre solo puede contener letras, espacios y ñ/Ñ.";

            if (!ValidarSoloLetras(c.Apellidos))
                return "El apellido solo puede contener letras, espacios y ñ/Ñ.";

            // 3. VALIDACIÓN TELÉFONO (solo números, longitud 8)
            if (!Regex.IsMatch(c.Telefono, @"^[0-9]{8}$"))  //   <--- expresion regular
                return "El teléfono debe contener exactamente 8 números.";

            // 4. VALIDACIÓN DE EMAIL (formato)
            if (!Regex.IsMatch(c.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))//   <--- expresion regular
                return "El correo electrónico no es válido.";

            // 5. VALIDAR LONGITUD DIRECCIÓN
            if (c.Direccion.Length > 100)
                return "La dirección no puede tener más de 100 caracteres.";

            return null; 
        }

        // Método para verficar que solo esten las letras no nuemros para nombre y apellido
        private static bool ValidarSoloLetras(string texto)
        {
            foreach (char ch in texto)
            {
                int ascii = (int)ch;

                bool esLetraMayus = ascii >= 65 && ascii <= 90;   // A-Z
                bool esLetraMinus = ascii >= 97 && ascii <= 122; // a-z
                bool esEnieMinus = ascii == 241; // ñ
                bool esEnieMayus = ascii == 209; // Ñ
                bool esEspacio = ascii == 32;  // espacio

                if (!esLetraMayus && !esLetraMinus && !esEnieMinus && !esEnieMayus && !esEspacio)
                {
                    return false;
                }
            }
            return true;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtId_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void TxtDireccion_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void TxtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void TxtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtApellido_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
