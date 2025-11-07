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
        
        public static void Create(Asientos a)
        {
           
            if (string.IsNullOrWhiteSpace(a.descripcion))
            {
                throw new ArgumentException("La descripción del asiento no puede estar vacía.");
            }
           
            if (a.tipoAsiento == null || a.tipoAsiento.id <= 0)
            {
                throw new ArgumentException("Debe seleccionar un tipo de asiento válido.");
            }

          
            DAsientos.Create(a);
        }
       
        public static void Update(Asientos a)
        {
        
            if (a.id <= 0)
            {
                throw new ArgumentException("ID de asiento no válido para actualización.");
            }

            if (string.IsNullOrWhiteSpace(a.descripcion))
            {
                throw new ArgumentException("La descripción del asiento no puede estar vacía.");
            }
            if (a.tipoAsiento == null || a.tipoAsiento.id <= 0)
            {
                throw new ArgumentException("Debe seleccionar un tipo de asiento válido.");
            }

            DAsientos.Update(a);
        }

        public static void Delete(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("ID de asiento no válido para eliminación.");
            }

            DAsientos.Delete(id);
        }
     
        public static List<Asientos> GetAll()
        {
 
            return DAsientos.GetAll();
        }
    }
}
