using Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DComprobantes
    {
        public static List<Comprobantes> GetById(TipoComprobantes tipoComprobante) //LISTA POR TIPO DE COMPROBANTE
        {
            List<Comprobantes> lista = new List<Comprobantes>();
            //List<TipoComprobantes> tipos = DTipoComprobante.GetAll();
            string sql = @"SELECT id, descripcion, numero, monto, fecha FROM Comprobantes WHERE tipoComprobanteId = @tipoComprobanteId";
            using (SqlConnection connection = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    cmd.Parameters.AddWithValue("@tipoComprobanteId", tipoComprobante.id);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Comprobantes comp = new Comprobantes
                            {
                                id = reader.GetInt32(0),
                                descripcion = reader.GetString(1),
                                numero = reader.GetString(2),
                                monto = reader.GetDecimal(3),
                                fecha = reader.GetDateTime(4),
                                tipoComprobante = tipoComprobante
                            };
                            lista.Add(comp);
                        }
                    }
                }
            }
            return lista;
        }

        public static List<Comprobantes> GetAll() //LISTAR
        {
            List<Comprobantes> lista = new List<Comprobantes>();
            using (SqlConnection connection = Db.GetConnection())
            {
                string sql = @"SELECT  Comprobantes.id,
                        Comprobantes.descripcion, Comprobantes.numero, Comprobantes.monto, Comprobantes.fecha,
                        Comprobantes.tipoComprobanteId, TipoComprobantes.descripcion FROM Comprobantes 
                        INNER JOIN TipoComprobantes ON Comprobantes.tipoComprobanteId = TipoComprobantes.id";
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Comprobantes comp = new Comprobantes
                            {
                                id = reader.GetInt32(0),
                                descripcion = reader.GetString(1),
                                numero = reader.GetString(2),
                                monto = reader.GetDecimal(3),
                                fecha = reader.GetDateTime(4),
                                tipoComprobante = new TipoComprobantes
                                {
                                    id = reader.GetInt32(5),
                                    descripcion = reader.GetString(6)
                                }
                            };
                            lista.Add(comp);
                        }
                    }
                }
                return lista;
            }
        }

        public static void Create(Comprobantes comp) //AGREGAR
        {
            string sql = @"INSERT INTO Comprobantes (descripcion, numero, monto, fecha, tipoComprobanteId) VALUES (@desc, @num, @monto, @fecha, @tipo)";
            using (SqlConnection connection = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    cmd.Parameters.Add("@desc", System.Data.SqlDbType.NVarChar, 200).Value = comp.descripcion;
                    cmd.Parameters.Add("@num", System.Data.SqlDbType.NVarChar, 50).Value = comp.numero;
                    cmd.Parameters.Add("@monto", System.Data.SqlDbType.Decimal, 18).Value = comp.monto;
                    cmd.Parameters.Add("@fecha", System.Data.SqlDbType.Date).Value = comp.fecha;
                    cmd.Parameters.Add("@tipo", System.Data.SqlDbType.Int).Value = comp.tipoComprobante.id;
                    /*cmd.Parameters.AddWithValue("@desc", comp.descripcion);
                    cmd.Parameters.AddWithValue("@num", comp.numero);
                    cmd.Parameters.AddWithValue("@monto", comp.monto);
                    cmd.Parameters.AddWithValue("@fecha", comp.fecha);
                    cmd.Parameters.AddWithValue("@tipo", comp.tipoComprobante);*/
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void Update(Comprobantes comp) //MODIFICAR
        {
            string sql = @"UPDATE Comprobantes SET descripcion = @desc, numero = @num, monto = @monto, fecha = @fecha, tipoComprobanteId = @tipo WHERE id = @id";
            using (SqlConnection connection = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    cmd.Parameters.Add("@desc", System.Data.SqlDbType.NVarChar, 200).Value = comp.descripcion;
                    cmd.Parameters.Add("@num", System.Data.SqlDbType.NVarChar, 50).Value = comp.numero;
                    cmd.Parameters.Add("@monto", System.Data.SqlDbType.Decimal, 18).Value = comp.monto;
                    cmd.Parameters.Add("@fecha", System.Data.SqlDbType.Date).Value = comp.fecha;
                    cmd.Parameters.Add("@tipo", System.Data.SqlDbType.Int).Value = comp.tipoComprobante.id;
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = comp.id;
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public static void Delete(Comprobantes comp) //ELIMINAR
        {
            string sql = @"DELETE FROM Comprobantes WHERE id = @id";
            using (SqlConnection connection = Db.GetConnection())
            {
                using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    connection.Open();
                    cmd.Parameters.Add("@id", System.Data.SqlDbType.Int).Value = comp.id;
                    //cmd.Parameters.AddWithValue("@id", comp.id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
