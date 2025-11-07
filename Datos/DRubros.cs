using Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DRubros
    {
        public static void Create(Rubros r)
        {
            string sql = @"
                    INSERT INTO Rubros (descripcion, tipoRubro)
                    VALUES (@descripcion, @tipoRubro)
                ";

            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@descripcion", System.Data.SqlDbType.NVarChar).Value = r.descripcion;
                    cmd.Parameters.Add("@tipoRubro", System.Data.SqlDbType.Int).Value = r.tipoRubro;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Rubros> GetAll()
        {
            List<Rubros> lista = new List<Rubros>();
            string sql = @"Select * from Rubros Order By id";

            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Rubros r = new Rubros
                            {
                                id = reader.GetInt32(0),
                                descripcion = reader.GetString(1),
                                tipoRubro = reader.GetInt32(2)
                            };
                            lista.Add(r);
                        }
                    }
                }
            }
            return lista;
        }

        public static void Delete(int id)
        {
            string sql = @"Delete from Rubros Where id = @id";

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


        public static void Update(Rubros r)
        {
            string sql = @"
                    UPDATE Rubros SET
                    descripcion = @descripcion,
                    tipoRubro = @tipoRubro
                    WHERE id = @id
                ";

            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = r.id;
                    cmd.Parameters.Add("@descripcion", System.Data.SqlDbType.NVarChar).Value = r.descripcion;
                    cmd.Parameters.Add("@tipoRubro", System.Data.SqlDbType.Int).Value = r.tipoRubro;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
