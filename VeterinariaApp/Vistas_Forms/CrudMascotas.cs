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
    public partial class CrudMascotas : Form
    {
        public CrudMascotas()
        {
            InitializeComponent();
        }

        private void AgregarColumnasDeAccion()
        {
            // Verifica que no se hayan agregado ya
            if (!dvgTablaMascotas.Columns.Contains("btnEditar"))
            {
                // Botón Editar
                DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn();
                btnEditar.Name = "btnEditar";
                btnEditar.HeaderText = "Actualizar";
                btnEditar.Text = "Editar";
                btnEditar.UseColumnTextForButtonValue = true;
                dvgTablaMascotas.Columns.Add(btnEditar);
            }

            if (!dvgTablaMascotas.Columns.Contains("btnEliminar"))
            {
                // Botón Eliminar
                DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
                btnEliminar.Name = "btnEliminar";
                btnEliminar.HeaderText = "Eliminar";
                btnEliminar.Text = "Eliminar";
                btnEliminar.UseColumnTextForButtonValue = true;
                dvgTablaMascotas.Columns.Add(btnEliminar);
            }
        }

        private void CargarMascotas()
        {
            dvgTablaMascotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgTablaMascotas.ReadOnly = true;
            dvgTablaMascotas.DataSource = MascotaDAL.Listar();
        }

        private void CrudMascotas_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarMascotas();
            AgregarColumnasDeAccion();
        }

        private void CargarClientes()
        {
            var lista = ClienteDAL.Listar();
            cmbClientes.DataSource = lista;
            cmbClientes.DisplayMember = "Nombres";
            cmbClientes.ValueMember = "IdCliente";
        }

        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            agregarMascotas();
        }

        private void btnActualizarCliente_Click(object sender, EventArgs e)
        {
            actualizarMascotas();
        }

        //Mantenimiento Mascotas

        private void agregarMascotas()
        {
            try
            {
                // Validar campos vacíos antes de parsear
                if (cmbClientes.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEdad.Text))
                {
                    MessageBox.Show("La edad es obligatoria.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Intentar parsear la edad
                int edad;
                if (!int.TryParse(txtEdad.Text.Trim(), out edad))
                {
                    MessageBox.Show("La edad debe ser un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Mascota m = new Mascota
                {
                    IdCliente = (int)cmbClientes.SelectedValue,
                    NombreMascota = txtNombre.Text.Trim(),
                    Especie = txtEspecie.Text.Trim(),
                    Edad = edad
                };

                // VALIDACIÓN
                string error = ValidarMascota(m);

                if (error != null)
                {
                    MessageBox.Show(error, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MascotaDAL.Agregar(m);
                MessageBox.Show("Mascota agregada correctamente");
                LimpiarCampos();

                CargarClientes();
                CargarMascotas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar mascota: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void actualizarMascotas()
        {
            try
            {
                // Validar campos vacíos antes de parsear
                if (cmbClientes.SelectedValue == null)
                {
                    MessageBox.Show("Debe seleccionar un cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEdad.Text))
                {
                    MessageBox.Show("La edad es obligatoria.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Intentar parsear la edad
                int edad;
                if (!int.TryParse(txtEdad.Text.Trim(), out edad))
                {
                    MessageBox.Show("La edad debe ser un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //Creamos un objeto tipo Mascota
                Mascota m = new Mascota
                {
                    IdMascota = Convert.ToInt32(txtId.Text),
                    IdCliente = (int)cmbClientes.SelectedValue,
                    NombreMascota = txtNombre.Text.Trim(),
                    Especie = txtEspecie.Text.Trim(),
                    Edad = edad
                };

                // VALIDACIÓN
                string error = ValidarMascota(m);

                if (error != null)
                {
                    MessageBox.Show(error, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                //mandamos los datos a nuestro método para actualizar en dal
                MascotaDAL.Actualizar(m);
                MessageBox.Show("Mascota actualizada correctamente");
                LimpiarCampos();

                CargarClientes();
                CargarMascotas();
            }
            catch (Exception e)
            {
                MessageBox.Show("Error al actualizar mascota: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void eliminarMascotas(int id)
        {
            //aqui pasa con el mismo caso del usuario con el estado

            // Mostrar un MessageBox de confirmación
            DialogResult resultado = MessageBox.Show(
                "¿Estás seguro de que quieres eliminar esta Mascota?", // Mensaje
                "Confirmar eliminación", // Título de la ventana
                MessageBoxButtons.YesNo, // Botones de Yes (Sí) y No
                MessageBoxIcon.Question, // Icono de pregunta
                MessageBoxDefaultButton.Button2); // Botón predeterminado (No)

            // Comprobar la respuesta del usuario
            if (resultado == DialogResult.Yes)
            {
                // Si el usuario seleccionó "Sí", proceder con la eliminación
                MascotaDAL.Eliminar(id);
                MessageBox.Show("¡Mascota eliminada con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarClientes();
                CargarMascotas();
            }
            else
            {
                // Si el usuario seleccionó "No", no hacer nada
                MessageBox.Show("La Mascota no fue eliminada.", "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dvgTablaMascotas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verifica click en el botón editar
            if (e.RowIndex >= 0 && dvgTablaMascotas.Columns[e.ColumnIndex].Name == "btnEditar")
            {
                // Captura los datos de la fila seleccionada
                DataGridViewRow fila = dvgTablaMascotas.Rows[e.RowIndex];

                int IdMascota = Convert.ToInt32(fila.Cells["IdMascota"].Value);
                int IdCliente = Convert.ToInt32(fila.Cells["IdCliente"].Value);
                string Nombres = fila.Cells["NombreMascota"].Value.ToString();
                string Especie = fila.Cells["Especie"].Value.ToString();
                string Edad = fila.Cells["Edad"].Value.ToString();

                //pasamos los datos obtenidos hacia una función para manejarlos
                llenandoFormulario(IdMascota, IdCliente, Nombres, Especie, Edad);
            }
            // Verifica click en el botón eliminar
            if (e.RowIndex >= 0 && dvgTablaMascotas.Columns[e.ColumnIndex].Name == "btnEliminar")
            {
                // Captura los datos de la fila seleccionada
                DataGridViewRow fila = dvgTablaMascotas.Rows[e.RowIndex];

                int IdMascota = Convert.ToInt32(fila.Cells["IdMascota"].Value);
                //pasamos el Id a una función para manejarlo mejor
                eliminarMascotas(IdMascota);
            }
        }

        private void llenandoFormulario(int idmascota, int idcliente, string n, string e, string ed)
        {
            //llenado campos de la interfaz de mascota para actualizar 

            try
            {
                //llenando
                txtId.Text = Convert.ToString(idmascota);
                cmbClientes.SelectedValue = idcliente;
                txtNombre.Text = n;
                txtEspecie.Text = e;
                txtEdad.Text = ed;

                btnAgregarMascota.Visible = false;
                btnActualizarMascota.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            txtId.Text = string.Empty;
            cmbClientes.SelectedIndex = -1; // deselecciona el combo
            txtNombre.Text = string.Empty;
            txtEspecie.Text = string.Empty;
            txtEdad.Text = string.Empty;

            btnAgregarMascota.Visible = true;
            btnActualizarMascota.Visible = false;
        }

        public static string ValidarMascota(Mascota m)
        {
            // CAMPOS VACÍOS
            if (string.IsNullOrWhiteSpace(m.NombreMascota))
                return "El nombre de la mascota no puede estar vacío.";

            if (string.IsNullOrWhiteSpace(m.Especie))
                return "La especie no puede estar vacía.";

            // VALIDAR NOMBRE SOLO LETRAS
            if (!ValidarSoloLetras(m.NombreMascota))
                return "El nombre de la mascota solo puede contener letras, espacios y ñ/Ñ.";

            // VALIDAR ESPECIE SOLO LETRAS
            if (!ValidarSoloLetras(m.Especie))
                return "La especie solo puede contener letras, espacios y ñ/Ñ.";

            // VALIDAR EDAD SOLO NÚMEROS
            if (m.Edad < 0 || m.Edad > 40) // 40 es razonable (perros/gatos)
                return "La edad debe ser un número válido entre 0 y 40 años.";

            return null;
        }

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
                    return false;
            }
            return true;
        }
    }
}