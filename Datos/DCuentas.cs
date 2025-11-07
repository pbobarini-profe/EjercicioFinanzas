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
        public static void Create(Cuentas c)
        {
            string sql = @"
                INSERT INTO Cuentas (Descripcion, RubroId)
                VALUES (@Descripcion, @RubroId)
            ";

            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@descripcion", c.descripcion);
                    cmd.Parameters.AddWithValue("@rubroId", c.rubro.id);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<Cuentas> GetAll()
        {
            List<Cuentas> lista = new List<Cuentas>();
            string sql = @"
                SELECT c.id, c.descripcion, r.id AS rubroId, r.descripcion AS RubroDescripcion, r.tipoRubro
                FROM Cuentas c
                INNER JOIN Rubros r ON c.rubroId = r.id
                ORDER BY c.id
            ";

            using (SqlConnection cn = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Rubros rubro = new Rubros
                            {
                                id = reader.GetInt32(2),                  
                                descripcion = reader.GetString(3),        
                                tipoRubro = reader.GetInt32(4)            
                            };

                            Cuentas cuenta = new Cuentas
                            {
                                id = reader.GetInt32(0),                  
                                descripcion = reader.GetString(1),        
                                rubro = rubro
                            };


                            lista.Add(cuenta);
                        }
                    }
                }
            }

            return lista;
        }

        public static void Delete(int id)
        {
            string sql = @"Delete from Cuentas Where id = @id";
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

        public static void Update(Cuentas c)
        {
            //definimo instruccion SQL
            string sql = @"
                    UPDATE Cuentas SET
                    descripcion = @descripcion,
                    rubroId = @rubroId
                    WHERE id = @id
                ";
            //creamos SqlConnection
            using (SqlConnection cn = Db.GetConnection())
            {
                //Creamos SqlCommand
                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {

                    // Definimos los parametros que esta en el SQL

                    cmd.Parameters.Add("@descripcion", System.Data.SqlDbType.NVarChar).Value = c.descripcion;
                    cmd.Parameters.Add("@rubroId", System.Data.SqlDbType.Int).Value = c.rubro.id;
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = c.id;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
