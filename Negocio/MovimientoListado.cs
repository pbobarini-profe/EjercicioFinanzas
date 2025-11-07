using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class MovimientoListado
    {
        public int id { get; set; }
        public string cuenta { get; set; }
        public string asiento { get; set; }
        public int debeHaber { get; set; }
        public decimal monto { get; set; }
    }
}
