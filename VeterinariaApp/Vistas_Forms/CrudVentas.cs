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
    public partial class CrudVentas : Form
    {
        List<DetalleCompra> listaDetalle = new List<DetalleCompra>();

        public CrudVentas()
        {
            InitializeComponent();
        }

        private void CrudVentas_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarProductos();
            ConfigurarTablaDetalle();
        }

        private void ConfigurarTablaDetalle()
        {
            dgvDetalle.Columns.Clear();
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.AllowUserToAddRows = false;

            // IMPORTANTE: Agregar columna oculta para IdProducto
            DataGridViewTextBoxColumn colIdProducto = new DataGridViewTextBoxColumn();
            colIdProducto.Name = "IdProducto";
            colIdProducto.Visible = false; // Oculta pero guarda el ID
            dgvDetalle.Columns.Add(colIdProducto);

            dgvDetalle.Columns.Add("Producto", "Producto");
            dgvDetalle.Columns.Add("Cantidad", "Cantidad");
            dgvDetalle.Columns.Add("Precio", "Precio");
            dgvDetalle.Columns.Add("Subtotal", "Subtotal");

            DataGridViewButtonColumn colEliminar = new DataGridViewButtonColumn();
            colEliminar.Name = "btnEliminar";
            colEliminar.Text = "Eliminar";
            colEliminar.UseColumnTextForButtonValue = true;
            dgvDetalle.Columns.Add(colEliminar);
        }

        private void CargarClientes()
        {
            var clientes = ClienteDAL.Listar();
            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nombres";
            cmbCliente.ValueMember = "IdCliente";
        }

        private void CargarProductos()
        {
            var productos = ProductoDAL.Listar();
            cmbProducto.DataSource = productos;
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "IdProducto";
        }

        private void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedValue != null && cmbProducto.SelectedItem is Producto)
            {
                var producto = (Producto)cmbProducto.SelectedItem;
                txtPrecio.Text = producto.Precio.ToString("0.00");
            }
        }

        private void txtEspecie_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtCantidad.Text, out int cant) &&
            decimal.TryParse(txtPrecio.Text, out decimal precio))
            {
                txtSubtotal.Text = (cant * precio).ToString("0.00");
            }
            else
            {
                txtSubtotal.Text = "0.00";
            }
        }

        private void btnAgregraProducto_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (cmbProducto.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Cantidad inválida. Debe ser mayor a 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var producto = (Producto)cmbProducto.SelectedItem;

            // Crear detalle con TODOS los datos necesarios
            DetalleCompra det = new DetalleCompra
            {
                IdProducto = producto.IdProducto,        // ← ESTE ES EL CRÍTICO
                Cantidad = cantidad,
                PrecioUnitario = producto.Precio,
                Subtotal = producto.Precio * cantidad
            };

            // Agregar a la lista
            listaDetalle.Add(det);

            // Agregar a la tabla visual - INCLUIR IdProducto en columna oculta
            dgvDetalle.Rows.Add(
                producto.IdProducto,                      // ← Columna oculta con ID
                producto.Nombre,
                det.Cantidad,
                det.PrecioUnitario.ToString("0.00"),
                det.Subtotal.ToString("0.00")
            );

            ActualizarTotal();
            LimpiarCamposProducto();
        }

        private void dgvDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvDetalle.Columns["btnEliminar"].Index && e.RowIndex >= 0)
            {
                // Verificar que el índice sea válido
                if (e.RowIndex < listaDetalle.Count)
                {
                    listaDetalle.RemoveAt(e.RowIndex);
                    dgvDetalle.Rows.RemoveAt(e.RowIndex);
                    ActualizarTotal();
                }
            }
        }

        private void ActualizarTotal()
        {
            decimal total = 0;
            foreach (var d in listaDetalle)
                total += d.Subtotal;

            txtTotal.Text = total.ToString("0.00");
        }

        private void LimpiarCamposProducto()
        {
            txtCantidad.Clear();
            txtSubtotal.Clear();
            // Opcional: resetear el combo de producto
            if (cmbProducto.Items.Count > 0)
                cmbProducto.SelectedIndex = 0;
        }

        private void btnGuardarVenta_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (cmbCliente.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un cliente.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listaDetalle.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Construir objeto Compra
                Compra compra = new Compra
                {
                    IdCliente = (int)cmbCliente.SelectedValue,
                    Fecha = dtpFecha.Value.Date,
                    Total = decimal.Parse(txtTotal.Text)
                };

                // Guardar en BD - listaDetalle YA tiene los IdProducto correctos
                CompraDAL.GuardarCompra(compra, listaDetalle);

                MessageBox.Show("Compra registrada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiar UI
                listaDetalle.Clear();
                dgvDetalle.Rows.Clear();
                txtTotal.Text = "0.00";
                txtCantidad.Clear();
                txtSubtotal.Clear();

                // Opcional: resetear fecha a hoy
                dtpFecha.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar compra: " + ex.Message + "\n\n" + ex.StackTrace,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerVentas_Click(object sender, EventArgs e)
        {
            VerVentas formulario = new VerVentas();
            formulario.ShowDialog();
        }
    }
}