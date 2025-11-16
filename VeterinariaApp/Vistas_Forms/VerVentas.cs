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
    public partial class VerVentas : Form
    {

        private List<Compra> listaCompras = new List<Compra>();

        public VerVentas()
        {
            InitializeComponent();
        }

        private void VerVentas_Load(object sender, EventArgs e)
        {
            CargarVentas();
        }

        private void CargarVentas()
        {
            dvgVentasList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dvgVentasList.ReadOnly = true;
            dvgVentasList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Guardamos la lista completa
            listaCompras = CompraDAL.Listar();

            // La mostramos en la tabla
            dvgVentasList.DataSource = listaCompras;
        }

        private void txtFiltroNombre_TextChanged(object sender, EventArgs e)
        {
            if (listaCompras == null || listaCompras.Count == 0)
                return;

            string texto = txtFiltroNombre.Text.Trim().ToLower();

            var filtrado = listaCompras
                .Where(x => x.NombreCliente.ToLower().Contains(texto))
                .ToList();

            dvgVentasList.DataSource = filtrado;
        }

    }
}
