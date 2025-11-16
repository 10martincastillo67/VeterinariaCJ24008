using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VeterinariaApp.DAL;
using VeterinariaApp.Modelos;

namespace VeterinariaApp.Vistas_Forms
{
    public partial class CrudProductos : Form
    {
        public CrudProductos()
        {
            InitializeComponent();
        }

        private void btnAgregarProductos_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar precio antes de parsear
                if (string.IsNullOrWhiteSpace(txtPrecio.Text))
                {
                    MessageBox.Show("El precio es obligatorio.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrecio.Focus();
                    return;
                }

                // Convertir precio de forma segura
                decimal precio;
                if (!ConvertirPrecio(txtPrecio.Text, out precio))
                {
                    MessageBox.Show(
                        "El precio ingresado no es válido.\n" +
                        "Use solo números y punto decimal.\n" +
                        "Ejemplo: 25.50",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtPrecio.Focus();
                    txtPrecio.SelectAll();
                    return;
                }

                Producto p = new Producto
                {
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Precio = precio
                };

                string error = ValidarProducto(p);

                if (error != null)
                {
                    MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProductoDAL.Agregar(p);
                MessageBox.Show("Producto agregado correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar producto: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnActualizarProcuductos_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar precio antes de parsear
                if (string.IsNullOrWhiteSpace(txtPrecio.Text))
                {
                    MessageBox.Show("El precio es obligatorio.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrecio.Focus();
                    return;
                }

                // Convertir precio de forma segura
                decimal precio;
                if (!ConvertirPrecio(txtPrecio.Text, out precio))
                {
                    MessageBox.Show(
                        "El precio ingresado no es válido.\n" +
                        "Use solo números y punto decimal.\n" +
                        "Ejemplo: 25.50",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtPrecio.Focus();
                    txtPrecio.SelectAll();
                    return;
                }

                Producto p = new Producto
                {
                    IdProducto = Convert.ToInt32(txtId.Text),
                    Nombre = txtNombre.Text.Trim(),
                    Descripcion = txtDescripcion.Text.Trim(),
                    Precio = precio
                };

                string error = ValidarProducto(p);

                if (error != null)
                {
                    MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ProductoDAL.Actualizar(p);
                MessageBox.Show("Producto actualizado correctamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar producto: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CrudProductos_Load(object sender, EventArgs e)
        {
            CargarProductos();
            AgregarColumnasDeAccion();

          
            txtPrecio.KeyPress += txtPrecio_KeyPress;
            txtPrecio.Leave += txtPrecio_Leave;
        }

        private void CargarProductos()
        {
            dgvProductos.DataSource = ProductoDAL.Listar();
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ReadOnly = true;

            // Formatear columna de precio
            if (dgvProductos.Columns.Contains("Precio"))
            {
                dgvProductos.Columns["Precio"].DefaultCellStyle.Format = "C2";
                dgvProductos.Columns["Precio"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void AgregarColumnasDeAccion()
        {
            if (!dgvProductos.Columns.Contains("btnEditar"))
            {
                DataGridViewButtonColumn btnEditar = new DataGridViewButtonColumn();
                btnEditar.Name = "btnEditar";
                btnEditar.HeaderText = "Editar";
                btnEditar.Text = "Editar";
                btnEditar.UseColumnTextForButtonValue = true;
                dgvProductos.Columns.Add(btnEditar);
            }

            if (!dgvProductos.Columns.Contains("btnEliminar"))
            {
                DataGridViewButtonColumn btnEliminar = new DataGridViewButtonColumn();
                btnEliminar.Name = "btnEliminar";
                btnEliminar.HeaderText = "Eliminar";
                btnEliminar.Text = "Eliminar";
                btnEliminar.UseColumnTextForButtonValue = true;
                dgvProductos.Columns.Add(btnEliminar);
            }
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvProductos.Columns[e.ColumnIndex].Name == "btnEditar")
            {
                var fila = dgvProductos.Rows[e.RowIndex];
                LlenarFormulario(
                    Convert.ToInt32(fila.Cells["IdProducto"].Value),
                    fila.Cells["Nombre"].Value.ToString(),
                    fila.Cells["Descripcion"].Value.ToString(),
                    fila.Cells["Precio"].Value.ToString()
                );
            }
            else if (dgvProductos.Columns[e.ColumnIndex].Name == "btnEliminar")
            {
                int id = Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells["IdProducto"].Value);
                EliminarProducto(id);
            }
        }

        private void LlenarFormulario(int id, string nombre, string descripcion, string precio)
        {
            txtId.Text = id.ToString();
            txtNombre.Text = nombre;
            txtDescripcion.Text = descripcion;

            // Limpiar formato de moneda antes de mostrar
            if (decimal.TryParse(precio, NumberStyles.Currency,
                CultureInfo.CurrentCulture, out decimal precioNum))
            {
                txtPrecio.Text = precioNum.ToString("0.00");
            }
            else
            {
                txtPrecio.Text = precio;
            }

            btnAgregarProductos.Visible = false;
            btnActualizarProcuductos.Visible = true;
        }

        private void LimpiarCampos()
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtDescripcion.Text = "";
            txtPrecio.Text = "";

            btnAgregarProductos.Visible = true;
            btnActualizarProcuductos.Visible = false;

            txtNombre.Focus();
        }

        private void EliminarProducto(int id)
        {
            if (MessageBox.Show("¿Seguro que deseas eliminar este producto?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    ProductoDAL.Eliminar(id);
                    MessageBox.Show("Producto eliminado correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // =========================
        //    VALIDACIONES
        // =========================
        private string ValidarProducto(Producto p)
        {
            if (string.IsNullOrWhiteSpace(p.Nombre))
                return "El nombre no puede estar vacío.";

            if (p.Nombre.Length < 3)
                return "El nombre debe tener al menos 3 caracteres.";

            if (!ValidarNombre(p.Nombre))
                return "El nombre solo puede contener letras, espacios y ñ.";

            if (p.Precio <= 0)
                return "El precio debe ser mayor a 0.";

            if (p.Precio > 999999.99m)
                return "El precio es demasiado alto (máximo: $999,999.99).";

            return null;
        }

        private bool ValidarNombre(string texto)
        {
            foreach (char ch in texto)
            {
                int ascii = (int)ch;

                bool mayus = ascii >= 65 && ascii <= 90;
                bool minus = ascii >= 97 && ascii <= 122;
                bool espacio = ascii == 32;
                bool enie = ascii == 241 || ascii == 209;

                if (!mayus && !minus && !espacio && !enie)
                    return false;
            }

            return true;
        }

      
        private bool ConvertirPrecio(string texto, out decimal resultado)
        {
            // Limpiar el texto
            string precioLimpio = texto.Trim()
                .Replace("$", "")       // Quitar símbolo de dólar
                .Replace(",", ".");     // Normalizar separador decimal

            // Intentar convertir
            return decimal.TryParse(precioLimpio, NumberStyles.Any,
                CultureInfo.InvariantCulture, out resultado) && resultado > 0;
        }

    
        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números, punto, coma, backspace
            if (!char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.' &&
                e.KeyChar != ',' &&
                e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                return;
            }

            // Permitir solo un separador decimal
            if ((e.KeyChar == '.' || e.KeyChar == ',') &&
                (txtPrecio.Text.Contains(".") || txtPrecio.Text.Contains(",")))
            {
                e.Handled = true;
            }
        }

     
        private void txtPrecio_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPrecio.Text))
                return;

            decimal precio;
            if (ConvertirPrecio(txtPrecio.Text, out precio))
            {
                txtPrecio.Text = precio.ToString("0.00");
            }
        }
    }
}