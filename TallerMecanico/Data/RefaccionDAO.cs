using MySql.Data.MySqlClient;
using System.Data;
using TallerMecanico.Models;

namespace TallerMecanico.Data
{
    public class RefaccionDAO
    {
        public static DataTable ObtenerTodas()
        {
            using var conn = Conexion.ObtenerConexion();
            conn.Open();

            string sql = "SELECT * FROM refacciones";
            MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static void Insertar(Refaccion r)
        {
            using var conn = Conexion.ObtenerConexion();
            conn.Open();

            string sql = @"INSERT INTO refacciones
            (codigo_refaccion, nombre, marca, precio_unitario,
             stock_actual, stock_minimo, proveedor)
            VALUES (@c,@n,@m,@p,@sa,@sm,@pr)";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@c", r.CodigoRefaccion);
            cmd.Parameters.AddWithValue("@n", r.Nombre);
            cmd.Parameters.AddWithValue("@m", r.Marca);
            cmd.Parameters.AddWithValue("@p", r.PrecioUnitario);
            cmd.Parameters.AddWithValue("@sa", r.StockActual);
            cmd.Parameters.AddWithValue("@sm", r.StockMinimo);
            cmd.Parameters.AddWithValue("@pr", r.Proveedor);
            cmd.ExecuteNonQuery();
        }

        public static void Eliminar(string codigo)
        {
            using var conn = Conexion.ObtenerConexion();
            conn.Open();

            string sql = "DELETE FROM refacciones WHERE codigo_refaccion=@c";
            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@c", codigo);
            cmd.ExecuteNonQuery();
        }

        public static void Actualizar(Refaccion r)
        {
            using var conn = Conexion.ObtenerConexion();
            conn.Open();

            string sql = @"UPDATE refacciones SET
                nombre=@n,
                marca=@m,
                precio_unitario=@p,
                stock_actual=@sa,
                stock_minimo=@sm,
                proveedor=@pr
                WHERE codigo_refaccion=@c";

            MySqlCommand cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@c", r.CodigoRefaccion);
            cmd.Parameters.AddWithValue("@n", r.Nombre);
            cmd.Parameters.AddWithValue("@m", r.Marca);
            cmd.Parameters.AddWithValue("@p", r.PrecioUnitario);
            cmd.Parameters.AddWithValue("@sa", r.StockActual);
            cmd.Parameters.AddWithValue("@sm", r.StockMinimo);
            cmd.Parameters.AddWithValue("@pr", r.Proveedor);
            cmd.ExecuteNonQuery();
        }
    }
}