using Datos;
using Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NCuentas
    {
        public static List<Cuentas> GetAll() => DCuentas.GetAll();
    }
}
