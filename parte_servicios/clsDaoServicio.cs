using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto1_u2
{
    // Clase que maneja las operaciones CRUD de la tabla servicios
    public class clsDaoServicio
    {
        // Agrega un nuevo servicio a la base de datos
        public bool Agregar(clsServicio servicio)
        {
            try
            {
                using (MySqlConnection cn = new Conexion().ObtenerConexion())
                {
                    cn.Open();

                    string sql = @"INSERT INTO servicios
                                   (nombre, descripcion, costo_base, tiempo_estimado)
                                   VALUES (@Nombre, @Descripcion, @Costo, @Tiempo)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        // Parámetros de SQL
                        cmd.Parameters.AddWithValue("@Nombre", servicio.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", servicio.Descripcion);
                        cmd.Parameters.AddWithValue("@Costo", servicio.CostoBase);
                        cmd.Parameters.AddWithValue("@Tiempo", servicio.TiempoEstimado);

                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar servicio:\n" + ex.Message);
                return false;
            }
        }

        // Devuelve todos los servicios registrados
        public DataTable Mostrar()
        {
            DataTable tabla = new DataTable();

            try
            {
                using (MySqlConnection cn = new Conexion().ObtenerConexion())
                {
                    cn.Open();

                    string sql = "SELECT * FROM servicios";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        da.Fill(tabla);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar servicios:\n" + ex.Message);
            }

            return tabla;
        }

        // Modifica un servicio existente
        public bool Modificar(clsServicio servicio)
        {
            try
            {
                using (MySqlConnection cn = new Conexion().ObtenerConexion())
                {
                    cn.Open();

                    string sql = @"UPDATE servicios SET
                                   nombre=@Nombre,
                                   descripcion=@Descripcion,
                                   costo_base=@Costo,
                                   tiempo_estimado=@Tiempo
                                   WHERE id_servicio=@Id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", servicio.Nombre);
                        cmd.Parameters.AddWithValue("@Descripcion", servicio.Descripcion);
                        cmd.Parameters.AddWithValue("@Costo", servicio.CostoBase);
                        cmd.Parameters.AddWithValue("@Tiempo", servicio.TiempoEstimado);
                        cmd.Parameters.AddWithValue("@Id", servicio.IdServicio);

                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar servicio:\n" + ex.Message);
                return false;
            }
        }

        // Elimina un servicio por su ID
        public bool Eliminar(int id)
        {
            try
            {
                using (MySqlConnection cn = new Conexion().ObtenerConexion())
                {
                    cn.Open();

                    string sql = "DELETE FROM servicios WHERE id_servicio=@Id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar servicio:\n" + ex.Message);
                return false;
            }
        }
    }
}
