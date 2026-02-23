using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;
using TallerMecanico.Data;

namespace TallerMecanico.Forms
{
    public partial class FrmServicios : Form
    {
        /// Constructor del formulario de Servicios
        public FrmServicios()
        {
            InitializeComponent();
        }
        /// Evento que se ejecuta al cargar el formulario
        private void FrmServicios_Load(object sender, EventArgs e)
        {
            // Carga los servicios al iniciar el formulario
            CargarServicios();
        }
        /// Obtiene los registros de la tabla servicios y los muestra en el DataGridView
        private void CargarServicios()
        {
            using (var con = Conexion.ObtenerConexion())
            {
                con.Open();
                string query = "SELECT * FROM servicios";
                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvServicios.DataSource = dt;
            }

            //CONFIGURACIÓN VISUAL DEL GRID
            dgvServicios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvServicios.RowHeadersVisible = false;
            dgvServicios.AllowUserToResizeRows = false;

            // Personalización de encabezados del grid
            dgvServicios.Columns["id_servicio"].HeaderText = "ID";
            dgvServicios.Columns["nombre"].HeaderText = "Servicio";
            dgvServicios.Columns["descripcion"].HeaderText = "Descripción";
            dgvServicios.Columns["costo_base"].HeaderText = "Costo";
            dgvServicios.Columns["tiempo_estimado"].HeaderText = "Horas";
        }
        /// Agrega un nuevo servicio a la base de datos
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validación de campos obligatorios
            if (!ValidarServicio()) return;
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre es obligatorio");
                return;
            }

            using (var con = Conexion.ObtenerConexion())
            {
                con.Open();
                string query = @"INSERT INTO servicios 
                                (nombre, descripcion, costo_base, tiempo_estimado)
                                VALUES (@n,@d,@c,@t)";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@n", txtNombre.Text);
                cmd.Parameters.AddWithValue("@d", txtDescripcion.Text);
                cmd.Parameters.AddWithValue("@c", nudCosto.Value);
                cmd.Parameters.AddWithValue("@t", nudTiempo.Value);
                cmd.ExecuteNonQuery();
            }
            CargarServicios();
            MessageBox.Show("Servicio agregado correctamente");
        }
        /// Modifica el servicio seleccionado
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!ValidarServicio()) return;
            if (dgvServicios.CurrentRow == null) return;

            int id = Convert.ToInt32(
                dgvServicios.CurrentRow.Cells["id_servicio"].Value);

            using (var con = Conexion.ObtenerConexion())
            {
                con.Open();
                string query = @"UPDATE servicios SET nombre=@n, descripcion=@d, costo_base=@c, tiempo_estimado=@t where id_servicio=@id";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@n", txtNombre.Text);
                cmd.Parameters.AddWithValue("@d", txtDescripcion.Text);
                cmd.Parameters.AddWithValue("@c", nudCosto.Value);
                cmd.Parameters.AddWithValue("@t", nudTiempo.Value);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            CargarServicios();
            MessageBox.Show("Servicio modificado");
        }
        /// Elimina el servicio seleccionado de la base de datos
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvServicios.CurrentRow == null) return;

            int id = Convert.ToInt32(
                dgvServicios.CurrentRow.Cells["id_servicio"].Value);

            if (MessageBox.Show("¿Eliminar este servicio?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var con = Conexion.ObtenerConexion())
                {
                    con.Open();
                    string query = "DELETE FROM servicios WHERE id_servicio=@id";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                CargarServicios();
            }
        }
        
        private void dgvServicios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtNombre.Text =
                dgvServicios.Rows[e.RowIndex].Cells["nombre"].Value.ToString();

            txtDescripcion.Text =
                dgvServicios.Rows[e.RowIndex].Cells["descripcion"].Value.ToString();

            nudCosto.Value = Convert.ToDecimal(
                dgvServicios.Rows[e.RowIndex].Cells["costo_base"].Value);

            nudTiempo.Value = Convert.ToDecimal(
                dgvServicios.Rows[e.RowIndex].Cells["tiempo_estimado"].Value);

            btnModificar.Enabled = true;
            btnEliminar.Enabled = true;
            btnAgregar.Enabled = false;
        }
        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnRefacciones_Click(object sender, EventArgs e)
        {
            FrmRefacciones frm = new FrmRefacciones();
            frm.Show();
        }
        /// Limpia los controles del formulario
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            nudCosto.Value = 0;
            nudTiempo.Value = 0;
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnAgregar.Enabled = true;
        }

        private bool ValidarServicio()
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre es obligatorio");
                return false;
            }

            if (nudCosto.Value <= 0)
            {
                MessageBox.Show("El costo debe ser mayor a 0");
                return false;
            }

            if (nudTiempo.Value <= 0)
            {
                MessageBox.Show("El tiempo estimado debe ser mayor a 0");
                return false;
            }

            return true;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
