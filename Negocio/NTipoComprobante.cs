using Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Negocio
{
    public class NTipoComprobante
    {
        public static void Create(TipoComprobantes tipo) // AGREGAR
        {
            try
            {
                DTipoComprobante.Create(tipo);
            }
            catch (Exception e)
            {
                throw e;
            }
            
        }

        public static void Update(TipoComprobantes tipo) //MODIFICAR
        {
            try
            {
                DTipoComprobante.Update(tipo);
            }
            catch(Exception e)
            {
                throw e;
            }
        }
        
        public static void Delete(TipoComprobantes tipo) //ELIMINAR
        {
            try
            {
                DTipoComprobante.Delete(tipo);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<TipoComprobantes> Get()
        {
            try
            {
                return DTipoComprobante.GetAll();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }
}
