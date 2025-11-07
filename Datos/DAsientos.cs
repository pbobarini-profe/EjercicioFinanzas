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
        public static void Create(Asientos a) {
            string sql = @"
                  INSERT INTO Asientos (fecha, descripcion, tipoAsientoId)  
                  VALUES(@fecha,@descripcion,@tipoAsientoId)
                ";
            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@fecha", System.Data.SqlDbType.DateTime).Value = a.fecha;
                    cmd.Parameters.Add("@descripcion", System.Data.SqlDbType.VarChar).Value = a.descripcion;
                    cmd.Parameters.Add("@tipoAsientoId", System.Data.SqlDbType.Int).Value = a.tipoAsiento.id;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static List<Asientos> GetAll()
        {
            List<Asientos> lista = new List<Asientos>();
            List<TiposAsientos> listaDeTipos = DTiposAsientos.GetAll();
            string sql = @"SELECT id, fecha, descripcion, tipoAsientoId FROM Asientos ORDER BY fecha";
            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read()) {
                            int idTiposAsientos = reader.GetInt32(3);
                            Asientos a = new Asientos
                            {
                                id= reader.GetInt32(0),
                                fecha = reader.GetDateTime(1),
                                descripcion = reader.GetString(2),
                                tipoAsiento = listaDeTipos.FirstOrDefault(tp => tp.id == idTiposAsientos)
                            };
                            lista.Add(a);
                            }
                    }
                }
            }  
                    return lista;
        }
        public static void Update(Asientos a)
        {
            string sql = @"
                  UPDATE Asientos SET
                  fecha = @fecha,
                  descripcion = @descripcion,
                  tipoAsientoId = @tipoAsientoId
                  WHERE id = @id
                ";
            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = a.id;
                    cmd.Parameters.Add("@fecha", System.Data.SqlDbType.DateTime).Value = a.fecha;
                    cmd.Parameters.Add("@descripcion", System.Data.SqlDbType.VarChar).Value = a.descripcion;
                    cmd.Parameters.Add("@tipoAsientoId", System.Data.SqlDbType.Int).Value = a.tipoAsiento.id;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void Delete(int id)
        {
            string sql = @"DELETE FROM Asientos WHERE id = @id";
            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = id;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }

        }
    }
}
