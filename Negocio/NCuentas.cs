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
        public static void Create(Cuentas c)
        {
            if (string.IsNullOrEmpty(c.descripcion))
                throw new Exception("La descripción no puede estar vacía.");
            DCuentas.Create(c);
        }

        public static List<Cuentas> Get()
        {
            return DCuentas.GetAll();
        }

        public static void Update(Cuentas c)
        {
            if (string.IsNullOrEmpty(c.descripcion))
                throw new Exception("La descripción no puede estar vacía.");
            DCuentas.Update(c);
        }

        public static void Delete(int id)
        {
            DCuentas.Delete(id);
        }
    }
}
