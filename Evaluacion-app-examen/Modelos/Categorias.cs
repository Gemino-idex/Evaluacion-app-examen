using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Evaluacion_app_examen.Modelos
{
    internal class Categorias
    {
        public static DataTable Obtener()
        {
            connection cnn = new connection();
            try
            {
                cnn.Conectar();
                String consulta = "SELECT * FROM categorias order by id desc";
                SqlCommand comando = new SqlCommand(consulta,
                cnn.ObtenerConexion());
                SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                DataTable dt = new DataTable();
                adaptador.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
                return null;
            }
            finally
            {
                cnn.Desconectar();
            }

        }
        public static bool Crear(string nombres)
        {
            connection cnn = new connection();
            try
            {
                cnn.Conectar();
                string consulta = "INSERT INTO categorias (nombres) VALUES (@nombres)";
                SqlCommand comando = new SqlCommand(consulta, cnn.ObtenerConexion());
                comando.Parameters.AddWithValue("@nombres", nombres);
                comando.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
                return false;
            }
            finally
            {
                cnn.Desconectar();
            }
        }
        public static bool Editar(int id, string nombres)
        {
            connection cnn = new connection();
            try
            {
                cnn.Conectar();
                string consulta = "UPDATE categorias set nombres = @nombres WHERE id = @id";
                SqlCommand comando = new SqlCommand(consulta, cnn.ObtenerConexion());
                comando.Parameters.AddWithValue("@id", id);
                comando.Parameters.AddWithValue("@nombres", nombres);
                comando.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
                return false;
            }
            finally
            {
                cnn.Desconectar();
            }
        }
        public static bool Eliminar(int id)
        {
            connection cnn = new connection();
            try
            {
                cnn.Conectar();
                string contulta = "DELETE FROM categorias WHERE id=@id";
                SqlCommand comando = new SqlCommand(contulta, cnn.ObtenerConexion());
                comando.Parameters.AddWithValue("@id", id);
                comando.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString());
                return false;
            }
            finally
            {
                cnn.Desconectar();
            }
        }
    }
}
