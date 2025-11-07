using Modelos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class DMovimientos
    {
        public static List<MovimientoListado> GetListado()
        {
            var lista = new List<MovimientoListado>();
            const string SQL = @"
                SELECT m.id,
                       c.descripcion AS cuenta,
                       a.descripcion AS asiento,
                       m.debeHaber,
                       m.monto
                FROM dbo.Movimientos m
                LEFT JOIN dbo.Cuentas c ON c.id = m.cuentaId
                LEFT JOIN dbo.MovimientosAsientos ma ON ma.movimientoId = m.id
                LEFT JOIN dbo.Asientos a ON a.id = ma.asientoId
                ORDER BY m.id DESC;";

            using (var cn = Db.GetConnection())
            using (var cmd = new SqlCommand(SQL, cn))
            {
                cn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new MovimientoListado
                        {
                            id = dr.GetInt32(0),
                            cuenta = dr.IsDBNull(1) ? "" : dr.GetString(1),
                            asiento = dr.IsDBNull(2) ? "" : dr.GetString(2),
                            debeHaber = dr.GetInt32(3),
                            monto = dr.GetDecimal(4)
                        });
                    }
                }
            }
            return lista;
        }

        public static int Create(Movimientos mo, int asientoId)
        {
            const string SQL_MOV = @"
                INSERT INTO dbo.Movimientos (cuentaId, comprobanteId, debeHaber, monto)
                VALUES (@cuentaId, @comprobanteId, @debeHaber, @monto);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            const string SQL_REL = @"
                INSERT INTO dbo.MovimientosAsientos (movimientoId, asientoId)
                VALUES (@movimientoId, @asientoId);";

            using (var cn = Db.GetConnection())
            {
                cn.Open();

                int nuevoId;
                using (var cmd = new SqlCommand(SQL_MOV, cn))
                {
                    cmd.Parameters.Add("@cuentaId", SqlDbType.Int).Value = mo.cuenta.id;

                    var pComprob = cmd.Parameters.Add("@comprobanteId", SqlDbType.Int);
                    pComprob.Value = (mo.comprobante == null) ? (object)DBNull.Value : mo.comprobante.id;

                    cmd.Parameters.Add("@debeHaber", SqlDbType.Int).Value = mo.debeHaber;

                    var pMonto = cmd.Parameters.Add("@monto", SqlDbType.Decimal);
                    pMonto.Precision = 18;
                    pMonto.Scale = 2;
                    pMonto.Value = mo.monto;

                    nuevoId = (int)cmd.ExecuteScalar();
                }

                using (var cmdRel = new SqlCommand(SQL_REL, cn))
                {
                    cmdRel.Parameters.Add("@movimientoId", SqlDbType.Int).Value = nuevoId;
                    cmdRel.Parameters.Add("@asientoId", SqlDbType.Int).Value = asientoId;
                    cmdRel.ExecuteNonQuery();
                }

                return nuevoId;
            }
        }

        public static void Update(Movimientos mo, int asientoId)
        {
            const string SQL_MOV = @"
                UPDATE dbo.Movimientos
                   SET cuentaId = @cuentaId,
                       comprobanteId = @comprobanteId,
                       debeHaber = @debeHaber,
                       monto = @monto
                 WHERE id = @id;";

            const string SQL_REL_UPSERT = @"
                IF EXISTS (SELECT 1 FROM dbo.MovimientosAsientos WHERE movimientoId = @id)
                    UPDATE dbo.MovimientosAsientos SET asientoId = @asientoId WHERE movimientoId = @id;
                ELSE
                    INSERT INTO dbo.MovimientosAsientos (movimientoId, asientoId) VALUES (@id, @asientoId);";

            using (var cn = Db.GetConnection())
            {
                cn.Open();

                using (var cmd = new SqlCommand(SQL_MOV, cn))
                {
                    cmd.Parameters.Add("@cuentaId", SqlDbType.Int).Value = mo.cuenta.id;

                    var pComprob = cmd.Parameters.Add("@comprobanteId", SqlDbType.Int);
                    pComprob.Value = (mo.comprobante == null) ? (object)DBNull.Value : mo.comprobante.id;

                    cmd.Parameters.Add("@debeHaber", SqlDbType.Int).Value = mo.debeHaber;

                    var pMonto = cmd.Parameters.Add("@monto", SqlDbType.Decimal);
                    pMonto.Precision = 18;
                    pMonto.Scale = 2;
                    pMonto.Value = mo.monto;

                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = mo.id;

                    cmd.ExecuteNonQuery();
                }

                using (var cmdRel = new SqlCommand(SQL_REL_UPSERT, cn))
                {
                    cmdRel.Parameters.Add("@id", SqlDbType.Int).Value = mo.id;
                    cmdRel.Parameters.Add("@asientoId", SqlDbType.Int).Value = asientoId;
                    cmdRel.ExecuteNonQuery();
                }
            }
        }

        public static void Delete(int id)
        {
            const string SQL_REL = @"DELETE FROM dbo.MovimientosAsientos WHERE movimientoId = @id;";
            const string SQL_MOV = @"DELETE FROM dbo.Movimientos WHERE id = @id;";

            using (var cn = Db.GetConnection())
            {
                cn.Open();
                using (var cmdRel = new SqlCommand(SQL_REL, cn))
                {
                    cmdRel.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    cmdRel.ExecuteNonQuery();
                }
                using (var cmdMov = new SqlCommand(SQL_MOV, cn))
                {
                    cmdMov.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    cmdMov.ExecuteNonQuery();
                }
            }
        }

        public static Movimientos GetById(int id)
        {
            const string SQL = @"
                SELECT m.id, m.cuentaId, m.comprobanteId, m.debeHaber, m.monto
                FROM dbo.Movimientos m
                WHERE m.id = @id;";

            using (var cn = Db.GetConnection())
            using (var cmd = new SqlCommand(SQL, cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cn.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Movimientos
                        {
                            id = dr.GetInt32(0),
                            cuenta = new Cuentas { id = dr.GetInt32(1) },
                            comprobante = dr.IsDBNull(2) ? null : new Comprobantes { id = dr.GetInt32(2) },
                            debeHaber = dr.GetInt32(3),
                            monto = dr.GetDecimal(4)
                        };
                    }
                }
            }
            return null;
        }
    }
}