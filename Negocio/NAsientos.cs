using Datos;
using Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NAsientos
    {
        public static List<Asientos> GetAll() => DAsientos.GetAll();
    }
}
