using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TallerMecanico.Data;
using TallerMecanico.Models;

namespace TallerMecanico.Forms
{
    public partial class FrmRefacciones : Form
    {
        /// Constructor del formulario de Refacciones
        public FrmRefacciones()
        {
            InitializeComponent();
        }
        /// Evento que se ejecuta al cargar el formulario
        private void FrmRefacciones_Load(object sender, EventArgs e)
        {
            // Carga los refacciones al iniciar el formulario
            CargarRefacciones();
        }
        /// Obtiene los registros de la tabla refacciones y los muestra en el DataGridView
        private void CargarRefacciones()
        {
            using (var con = Conexion.ObtenerConexion())
            {
                con.Open();

                string query = "SELECT * FROM refacciones";

                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvRefacciones.DataSource = dt;
            }
            foreach (DataGridViewRow row in dgvRefacciones.Rows)
            {
                int actual = Convert.ToInt32(row.Cells["stock_actual"].Value);
                int minimo = Convert.ToInt32(row.Cells["stock_minimo"].Value);

                if (actual <= minimo)
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                }
            }
        }
        /// Agrega una nueva refaccion a la base de datos
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validación de campos obligatorios
            if (!ValidarRefaccion()) return;
            if (txtCodigo.Text == "" || txtNombre.Text == "")
            {
                MessageBox.Show("Código y nombre son obligatorios");
                return;
            }

            using (var con = Conexion.ObtenerConexion())
            {
                con.Open();

                string query = @"INSERT INTO refacciones
                                (codigo_refaccion, nombre, marca, precio_unitario, stock_actual, stock_minimo, proveedor)
                                VALUES
                                (@codigo, @nombre, @marca, @precio, @stockActual, @stockMinimo, @proveedor)";

                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@marca", txtMarca.Text);
                cmd.Parameters.AddWithValue("@precio", nudPrecio.Value);
                cmd.Parameters.AddWithValue("@stockActual", nudStockActual.Value);
                cmd.Parameters.AddWithValue("@stockMinimo", nudStockMinimo.Value);
                cmd.Parameters.AddWithValue("@proveedor", txtProveedor.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Refacción agregada correctamente");

            LimpiarCampos();
            CargarRefacciones();
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtMarca.Clear();
            txtProveedor.Clear();

            nudPrecio.Value = 0;
            nudStockActual.Value = 0;
            nudStockMinimo.Value = 0;

            txtCodigo.Enabled = true;
        }

        private void dgvRefacciones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvRefacciones.Rows[e.RowIndex];

            txtCodigo.Text = fila.Cells["codigo_refaccion"].Value.ToString();
            txtNombre.Text = fila.Cells["nombre"].Value.ToString();
            txtMarca.Text = fila.Cells["marca"].Value.ToString();
            nudPrecio.Value = Convert.ToDecimal(fila.Cells["precio_unitario"].Value);
            nudStockActual.Value = Convert.ToInt32(fila.Cells["stock_actual"].Value);
            nudStockMinimo.Value = Convert.ToInt32(fila.Cells["stock_minimo"].Value);
            txtProveedor.Text = fila.Cells["proveedor"].Value.ToString();

            txtCodigo.Enabled = false;
            btnModificar.Enabled = true;
            btnEliminar.Enabled = true;
            btnAgregar.Enabled = false;
        }
        /// Modifica la refaccion seleccionado
        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!ValidarRefaccion()) return;
            using (var con = Conexion.ObtenerConexion())
            {
                con.Open();

                string query = @"UPDATE refacciones SET
                                nombre = @nombre,
                                marca = @marca,
                                precio_unitario = @precio,
                                stock_actual = @stockActual,
                                stock_minimo = @stockMinimo,
                                proveedor = @proveedor
                                WHERE codigo_refaccion = @codigo";

                MySqlCommand cmd = new MySqlCommand(query, con);

                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@marca", txtMarca.Text);
                cmd.Parameters.AddWithValue("@precio", nudPrecio.Value);
                cmd.Parameters.AddWithValue("@stockActual", nudStockActual.Value);
                cmd.Parameters.AddWithValue("@stockMinimo", nudStockMinimo.Value);
                cmd.Parameters.AddWithValue("@proveedor", txtProveedor.Text);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Refacción modificada");

            LimpiarCampos();
            CargarRefacciones();
        }
        /// Elimina la refaccion seleccionado de la base de datos
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "")
            {
                MessageBox.Show("Selecciona una refacción");
                return;
            }

            if (MessageBox.Show("¿Eliminar esta refacción?", "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            using (var con = Conexion.ObtenerConexion())
            {
                con.Open();

                string query = "DELETE FROM refacciones WHERE codigo_refaccion = @codigo";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@codigo", txtCodigo.Text);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Refacción eliminada");

            LimpiarCampos();
            CargarRefacciones();
        }
        /// Limpia los controles del formulario
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            btnModificar.Enabled = false;
            btnEliminar.Enabled = false;
            btnAgregar.Enabled = true;
        }

        private bool ValidarRefaccion()
        {
            if (txtCodigo.Text.Trim() == "")
            {
                MessageBox.Show("El código es obligatorio");
                return false;
            }

            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("El nombre es obligatorio");
                return false;
            }

            if (nudPrecio.Value <= 0)
            {
                MessageBox.Show("El precio debe ser mayor a 0");
                return false;
            }

            if (nudStockMinimo.Value > nudStockActual.Value)
            {
                MessageBox.Show("El stock mínimo no puede ser mayor al stock actual");
                return false;
            }

            return true;
        }
    }
}
