using MySql.Data.MySqlClient;
using proyecto1_u2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto1_u2
{
    // Clase que maneja las operaciones CRUD de la tabla refacciones
    internal class RefaccionDAO
    {
        Conexion conexion = new Conexion();

        // Obtener todas las refacciones
        public DataTable ObtenerRefacciones()
        {
            DataTable dt = new DataTable();

            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    string query = "SELECT * FROM refacciones";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, cn);
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar refacciones:\n" + ex.Message);
            }

            return dt;
        }

        // Agregar nueva refacción
        public bool Agregar(clsRefaccion refaccion)
        {
            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    string query = @"INSERT INTO refacciones
                                    (nombre, marca, precio_unitario, stock_actual, stock_minimo, proveedor)
                                    VALUES
                                    (@nombre, @marca, @precio, @stockActual, @stockMinimo, @proveedor)";

                    using (MySqlCommand cmd = new MySqlCommand(query, cn))
                    {
                        // Parámetros para evitar inyección SQL
                        cmd.Parameters.AddWithValue("@nombre", refaccion.Nombre);
                        cmd.Parameters.AddWithValue("@marca", refaccion.Marca);
                        cmd.Parameters.AddWithValue("@precio", refaccion.PrecioUnitario);
                        cmd.Parameters.AddWithValue("@stockActual", refaccion.StockActual);
                        cmd.Parameters.AddWithValue("@stockMinimo", refaccion.StockMinimo);
                        cmd.Parameters.AddWithValue("@proveedor", refaccion.Proveedor);

                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar refacción:\n" + ex.Message);
                return false;
            }
        }

        // Editar refacción existente
        public bool Editar(clsRefaccion refaccion)
        {
            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    string query = @"UPDATE refacciones 
                                    SET nombre=@nombre,
                                        marca=@marca,
                                        precio_unitario=@precio,
                                        stock_actual=@stockActual,
                                        stock_minimo=@stockMinimo,
                                        proveedor=@proveedor
                                    WHERE id_refaccion=@id";

                    using (MySqlCommand cmd = new MySqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@id", refaccion.IdRefaccion);
                        cmd.Parameters.AddWithValue("@nombre", refaccion.Nombre);
                        cmd.Parameters.AddWithValue("@marca", refaccion.Marca);
                        cmd.Parameters.AddWithValue("@precio", refaccion.PrecioUnitario);
                        cmd.Parameters.AddWithValue("@stockActual", refaccion.StockActual);
                        cmd.Parameters.AddWithValue("@stockMinimo", refaccion.StockMinimo);
                        cmd.Parameters.AddWithValue("@proveedor", refaccion.Proveedor);

                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar refacción:\n" + ex.Message);
                return false;
            }
        }

        // Eliminar refacción por ID
        public bool Eliminar(int id)
        {
            try
            {
                using (MySqlConnection cn = conexion.ObtenerConexion())
                {
                    cn.Open();

                    string query = "DELETE FROM refacciones WHERE id_refaccion=@id";

                    using (MySqlCommand cmd = new MySqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar refacción:\n" + ex.Message);
                return false;
            }
        }
    }
}