using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public static class DComprobantes
    {
        public static int GetDefaultId()
        {
            const string SQL = "SELECT TOP(1) id FROM dbo.Comprobantes ORDER BY id;";
            using (var cn = Db.GetConnection())
            using (var cmd = new SqlCommand(SQL, cn))
            {
                cn.Open();
                var obj = cmd.ExecuteScalar();
                if (obj == null || obj == System.DBNull.Value)
                    throw new System.Exception("No hay comprobantes cargados y 'comprobanteId' es NOT NULL.");
                return (int)obj;
            }
        }
    }
}
