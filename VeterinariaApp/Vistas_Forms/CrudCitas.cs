using System;
using System.Data;
using System.Windows.Forms;
using VeterinariaApp.DAL;
using VeterinariaApp.Modelos;

namespace VeterinariaApp.Vistas_Forms
{
    public partial class CrudCitas : Form
    {
        public CrudCitas()
        {
            InitializeComponent();
        }

        private void CrudCitas_Load(object sender, EventArgs e)
        {
            CargarMascotas();
            CargarCitas();
            AgregarColumnasDeAccion();

            cmbEstado.Items.AddRange(new string[] { "Programada", "Cancelada", "Completada" });

            // Configurar controles de fecha y hora
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpHora.Format = DateTimePickerFormat.Time;
            dtpHora.ShowUpDown = true;
        }

        private void CargarMascotas()
        {
            var lista = MascotaDAL.Listar();
            cmbMascotas.DataSource = lista;
            cmbMascotas.DisplayMember = "NombreMascota";
            cmbMascotas.ValueMember = "IdMascota";
        }

        private void CargarCitas()
        {
            dgvCitas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCitas.ReadOnly = true;
            dgvCitas.DataSource = CitaDAL.Listar();
        }

        private void AgregarColumnasDeAccion()
        {
            if (!dgvCitas.Columns.Contains("btnEditar"))
            {
                var btnEditar = new DataGridViewButtonColumn();
                btnEditar.Name = "btnEditar";
                btnEditar.HeaderText = "Editar";
                btnEditar.Text = "Editar";
                btnEditar.UseColumnTextForButtonValue = true;
                dgvCitas.Columns.Add(btnEditar);
            }

            if (!dgvCitas.Columns.Contains("btnEliminar"))
            {
                var btnEliminar = new DataGridViewButtonColumn();
                btnEliminar.Name = "btnEliminar";
                btnEliminar.HeaderText = "Eliminar";
                btnEliminar.Text = "Eliminar";
                btnEliminar.UseColumnTextForButtonValue = true;
                dgvCitas.Columns.Add(btnEliminar);
            }
        }

        private void llenandoFormulario(int idCita, int idMascota, DateTime fecha, TimeSpan hora, string motivo, string estado)
        {
            txtIdCita.Text = idCita.ToString();
            cmbMascotas.SelectedValue = idMascota;

            // FECHA → correctamente
            dtpFecha.Value = fecha.Date;

            // HORA → solo hora, sin contaminar con fecha
            dtpHora.Value = new DateTime(2000, 1, 1).Add(hora);

            txtMotivo.Text = motivo;
            cmbEstado.Text = estado;

            btnAgregarCita.Visible = false;
            btnActualizarCita.Visible = true;
        }

        private void LimpiarCampos()
        {
            txtIdCita.Text = "";
            cmbMascotas.SelectedIndex = -1;
            txtMotivo.Text = "";
            cmbEstado.SelectedIndex = -1;

            dtpFecha.Value = DateTime.Today;
            dtpHora.Value = new DateTime(2000, 1, 1).AddHours(8);

            btnAgregarCita.Visible = true;
            btnActualizarCita.Visible = false;
        }

        private void btnAgregarCita_Click(object sender, EventArgs e)
        {
            try
            {
                Cita c = new Cita
                {
                    IdMascota = (int)cmbMascotas.SelectedValue,
                    FechaCita = dtpFecha.Value.Date,
                    HoraCita = dtpHora.Value.TimeOfDay,
                    Motivo = txtMotivo.Text.Trim(),
                    Estado = cmbEstado.Text
                };

                string error = ValidarCita(c, esActualizacion: false);

                if (error != null)
                {
                    MessageBox.Show(error, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CitaDAL.Agregar(c);
                MessageBox.Show("Cita agregada correctamente");

                LimpiarCampos();
                CargarCitas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnActualizarCita_Click(object sender, EventArgs e)
        {
            try
            {
                Cita c = new Cita
                {
                    IdCita = Convert.ToInt32(txtIdCita.Text),
                    IdMascota = (int)cmbMascotas.SelectedValue,
                    FechaCita = dtpFecha.Value.Date,
                    HoraCita = dtpHora.Value.TimeOfDay,
                    Motivo = txtMotivo.Text.Trim(),
                    Estado = cmbEstado.Text
                };

                string error = ValidarCita(c, esActualizacion: true);

                if (error != null)
                {
                    MessageBox.Show(error, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                CitaDAL.Actualizar(c);
                MessageBox.Show("Cita actualizada correctamente");

                LimpiarCampos();
                CargarCitas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dgvCitas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvCitas.Columns[e.ColumnIndex].Name == "btnEditar")
            {
                var fila = dgvCitas.Rows[e.RowIndex];

                llenandoFormulario(
                    Convert.ToInt32(fila.Cells["IdCita"].Value),
                    Convert.ToInt32(fila.Cells["IdMascota"].Value),
                    Convert.ToDateTime(fila.Cells["FechaCita"].Value),          // FECHA ✔
                    TimeSpan.Parse(fila.Cells["HoraCita"].Value.ToString()),    // HORA ✔
                    fila.Cells["Motivo"].Value.ToString(),
                    fila.Cells["Estado"].Value.ToString()
                );
            }
            else if (dgvCitas.Columns[e.ColumnIndex].Name == "btnEliminar")
            {
                int id = Convert.ToInt32(dgvCitas.Rows[e.RowIndex].Cells["IdCita"].Value);
                eliminarCita(id);
            }
        }

        private void eliminarCita(int id)
        {
            var res = MessageBox.Show("¿Eliminar esta cita?", "Confirmación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (res == DialogResult.Yes)
            {
                CitaDAL.Eliminar(id);
                MessageBox.Show("Cita eliminada correctamente");
                CargarCitas();
            }
        }

        // ============================
        //     VALIDACIONES
        // ============================
        public static string ValidarCita(Cita c, bool esActualizacion)
        {
            DateTime hoy = DateTime.Today;

            if (c.IdMascota <= 0)
                return "Debe seleccionar una mascota.";

            if (!esActualizacion)
            {
                if (c.FechaCita < hoy)
                    return "La fecha no puede ser en el pasado.";
            }
            else
            {
                if (c.Estado != "Cancelada" && c.Estado != "Completada")
                {
                    if (c.FechaCita < hoy)
                        return "Solo citas completadas o canceladas pueden tener fecha pasada.";
                }
            }

            if (string.IsNullOrWhiteSpace(c.Motivo))
                return "El motivo no puede estar vacío.";

            if (!ValidarMotivo(c.Motivo))
                return "El motivo contiene caracteres no permitidos.";

            if (string.IsNullOrWhiteSpace(c.Estado))
                return "Debe seleccionar un estado.";

            return null;
        }

        private static bool ValidarMotivo(string texto)
        {
            foreach (char ch in texto)
            {
                int ascii = (int)ch;

                bool letra = (ascii >= 65 && ascii <= 90) || (ascii >= 97 && ascii <= 122);
                bool numero = ascii >= 48 && ascii <= 57;
                bool espacio = ascii == 32;
                bool enie = ascii == 241 || ascii == 209;
                bool simbolo = ascii == 46 || ascii == 44 || ascii == 45 || ascii == 40 || ascii == 41;

                if (!letra && !numero && !espacio && !enie && !simbolo)
                    return false;
            }
            return true;
        }
    }
}
