using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto1_u2
{
    // Clase encargada de crear la conexión con la base de datos
    public class Conexion
    {
        // Cadena de conexión a MySQL
        private string cadenaConexion =
            // "server=localhost;database=taller_mecanico;user=usuario_app;password=1234;";
            "server=20.75.95.88;port=3306;database=taller_mecanico;user=usuario_app;password=1234;";

        // Devuelve un objeto MySqlConnection listo para abrir
        public MySqlConnection ObtenerConexion()
        {
            MySqlConnection cn = new MySqlConnection(cadenaConexion);
            return cn;
        }
    }
}
