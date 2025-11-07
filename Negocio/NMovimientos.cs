using Datos;
using Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NMovimientos
    {
        public static int Create(Movimientos p, int asientoId) => DMovimientos.Create(p, asientoId);
        public static void Update(Movimientos p, int asientoId) => DMovimientos.Update(p, asientoId);
        public static void Delete(int id) => DMovimientos.Delete(id);
        public static Movimientos GetById(int id) => DMovimientos.GetById(id);

        public static List<MovimientoListado> GetListado()
        {
            var raw = DMovimientos.GetListado();
            return raw.Select(x => new MovimientoListado
            {
                id = x.id,
                cuenta = x.cuenta,
                asiento = x.asiento,
                debeHaber = x.debeHaber,
                monto = x.monto
            }).ToList();
        }
    }
}
