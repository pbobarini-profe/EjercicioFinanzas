using Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Datos
{
    public class DTipoComprobante
    {
        public static List<TipoComprobantes> GetAll() //LISTAR
        {
            List<TipoComprobantes> listaTipoComp = new List<TipoComprobantes>();
            string sql = @"SELECT id, descripcion FROM TipoComprobantes";
            using (SqlConnection connection = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TipoComprobantes tipoComp = new TipoComprobantes { id = reader.GetInt32(0), descripcion = reader.GetString(1) };
                            listaTipoComp.Add(tipoComp);
                        }
                    }
                }
            }
            return listaTipoComp;
        }

        public static void Create(TipoComprobantes tipo) //AGREGAR
        {
            string sql = @"INSERT INTO TipoComprobantes (descripcion) VALUES (@descripcion)";
            using (SqlConnection connection = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    //cmd.Parameters.AddWithValue("@descripcion", tipo.descripcion);
                    cmd.Parameters.Add("@descripcion", System.Data.SqlDbType.NVarChar, 200).Value = tipo.descripcion;
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void Update(TipoComprobantes tipo) //MODIFICAR
        {
            string sql = @"UPDATE TipoComprobantes SET descripcion = @descripcion WHERE id = @id";
            using (SqlConnection connection = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    cmd.Parameters.Add("@descripcion", System.Data.SqlDbType.NVarChar, 200).Value = tipo.descripcion; 
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = tipo.id;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void Delete(TipoComprobantes tipo) //ELIMINAR
        {
            string sql = @"DELETE FROM TipoComprobantes WHERE id = @id";
            using (SqlConnection connection = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = tipo.id;
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
