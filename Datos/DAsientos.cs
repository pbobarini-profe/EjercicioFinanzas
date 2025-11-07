using Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DAsientos
    {
        public static List<Asientos> GetAll()
        {
            var lista = new List<Asientos>();

            string sql = @"
                SELECT id,
                       CAST(descripcion AS NVARCHAR(200)) AS descripcion
                FROM dbo.Asientos       -- si tuvieras 'TipoAsientos' aparte, no cambia este SELECT
                ORDER BY descripcion;";

            using (SqlConnection cn = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Asientos
                        {
                            id = dr.GetInt32(0),
                            descripcion = dr.GetString(1)
                        });
                    }
                }
            }
            return lista;
        }
    }
}
