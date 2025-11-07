using Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DTiposAsientos
    {
      
        public static void Create(TiposAsientos t)
        {
            string sql = @"
                INSERT INTO TiposAsientos (descripcion) 
                VALUES (@descripcion)
            ";
            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@descripcion", System.Data.SqlDbType.VarChar).Value = t.descripcion;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    
        public static List<TiposAsientos> GetAll()
        {
            List<TiposAsientos> lista = new List<TiposAsientos>();
            string sql = @"SELECT id, descripcion FROM TiposAsientos ORDER BY descripcion";

            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new TiposAsientos
                            {
                                id = reader.GetInt32(0),
                                descripcion = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            return lista;
        }
        public static TiposAsientos GetById(int id)
        {
            TiposAsientos tipo = null;
            string sql = @"SELECT id, descripcion FROM TiposAsientos WHERE id = @id";

            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = id;
                    cn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) 
                        {
                            tipo = new TiposAsientos
                            {
                                id = reader.GetInt32(0),
                                descripcion = reader.GetString(1)
                            };
                        }
                    }
                }
            }
            return tipo;
        }
     
        public static void Update(TiposAsientos t)
        {
            string sql = @"
                UPDATE TiposAsientos SET
                descripcion = @descripcion
                WHERE id = @id
            ";
            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = t.id;
                    cmd.Parameters.Add("@descripcion", System.Data.SqlDbType.VarChar).Value = t.descripcion;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void Delete(int id)
        {
            string sql = @"DELETE FROM TiposAsientos WHERE id = @id";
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
