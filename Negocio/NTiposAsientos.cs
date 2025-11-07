using Datos;
using Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NTiposAsientos
    {
        public static void Create(TiposAsientos t)
        {
            if (string.IsNullOrWhiteSpace(t.descripcion))
            {
                throw new ArgumentException("La descripción del tipo de asiento no puede estar vacía.");
            }

            DTiposAsientos.Create(t);
        }

        public static void Update(TiposAsientos t)
        {
            if (t.id <= 0)
            {
                throw new ArgumentException("ID de tipo no válido para actualización.");
            }

            if (string.IsNullOrWhiteSpace(t.descripcion))
            {
                throw new ArgumentException("La descripción del tipo de asiento no puede estar vacía.");
            }

            DTiposAsientos.Update(t);
        }

        public static void Delete(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("ID de tipo no válido para eliminación.");
            }

            List<Asientos> asientos = DAsientos.GetAll();
            if (asientos.Any(a => a.tipoAsiento.id == id))
            {
                throw new InvalidOperationException("No se puede eliminar este tipo de asiento porque está siendo utilizado en uno o más asientos.");
            }

            DTiposAsientos.Delete(id);
        }

        public static List<TiposAsientos> GetAll()
        {
            return DTiposAsientos.GetAll();
        }

        public static TiposAsientos GetById(int id)
        {
            if (id <= 0) return null;
            return DTiposAsientos.GetById(id);
        }
    }
}
