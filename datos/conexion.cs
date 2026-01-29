using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace datos.DAL.Model   
{
    internal class conexion
    {
        private static string cadena = "Data Source=ALFREDOGRANADOS;Initial Catalog=LoginDB;Integrated Security=True";

        public static SqlConnection obtenerconexion()
        {
           return new SqlConnection(cadena);
        }

        public bool ValidarUsuario(string usuario, string clave)
        {
            bool existe = false;

            using (SqlConnection cn = conexion.obtenerconexion())
            {
                string sql = "SELECT COUNT(*) FROM Usuario WHERE Usuario=@u AND Clave=@c";
                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@c", clave);

                cn.Open();
                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                    existe = true;
            }

            return existe;
        }

    }
}
