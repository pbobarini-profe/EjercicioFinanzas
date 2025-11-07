using Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DCuentas
    {
        public static List<Cuentas> GetAll()
        {
            var lista = new List<Cuentas>();

            string sql = @"
                SELECT id,
                       CAST(descripcion AS NVARCHAR(200)) AS descripcion
                FROM dbo.Cuentas
                ORDER BY descripcion;";
            using (SqlConnection cn = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Cuentas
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