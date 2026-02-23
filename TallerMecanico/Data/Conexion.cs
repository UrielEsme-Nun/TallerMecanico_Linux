using MySql.Data.MySqlClient;

namespace TallerMecanico.Data
{
    /// Clase encargada de manejar la conexión con la base de datos MySQL alojada en un servidor Linux en Azure.
    public class Conexion
    {
        // Cadena de conexión a la base de datos en Azure
        private static string cadena =
            "Server=134.33.96.126;" +
            "Database=taller_mecanico;" +
            "User ID=taller;" +
            "Password=Taller@123;" +
            "Port=3306;" +
            "SslMode=Required;";


        /// Retorna una conexión MySQL lista para abrirse.
        public static MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(cadena);
        }
    }
}