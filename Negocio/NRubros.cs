using Datos;
using Modelos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NRubros
    {
        public static void Create(Rubros r)
        {
            try
            {
                DRubros.Create(r);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static void Update(Rubros r)
        {
            try
            {
                DRubros.Update(r);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static void Delete(int id)
        {
            try
            {
                DRubros.Delete(id);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static List<Rubros> Get()
        {
            try
            {
                return DRubros.GetAll();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
