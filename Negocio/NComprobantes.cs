using Datos;
using Modelos;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NComprobantes
    {
        public static void Create(Comprobantes comp) //AGREGAR
        {
            try
            {
                //VALIDACIONES 
                if (string.IsNullOrWhiteSpace(comp.descripcion)) throw new Exception("la descripción no puede estar vacía");
                if (string.IsNullOrWhiteSpace(comp.numero)) throw new Exception("el numero es obligatorio");
                if (comp.monto <= 0) throw new Exception("el monto debe ser mayor a cero");
                if (comp.fecha > DateTime.Now) throw new Exception("no podes predecir el futuro");
                if (comp.tipoComprobante == null || comp.tipoComprobante.id <= 0) throw new Exception("inserte un tipo de comprobante válido");
                //SI SE CUMPLEN ENTONCES    
                DComprobantes.Create(comp);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static void Update(Comprobantes comp) //MODIFICAR
        {
            try
            {
                //VALIDACIONES
                if (string.IsNullOrWhiteSpace(comp.descripcion)) throw new Exception("la descripcion no puede estar vacía");
                if (comp.id <= 0) throw new Exception("debe seleccionar un comprobante válido");
                if (comp.monto <= 0) throw new Exception("el monto debe ser mayor a cero");

                //SI SE CUMPLEN ENTONCES
                DComprobantes.Update(comp);
            }
            catch(Exception e)
            {
                throw e;
            }
        }
        public static void Delete(Comprobantes comp) //ELIMINAR
        {
            try
            {
                //VALIDACIONES
                if (comp.id <= 0) throw new Exception("tenés que seleccionar un comprobante válido");
                //SI SE CUMPLE ENTONCES
                DComprobantes.Delete(comp);
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public static List<Comprobantes> Get() //LISTAR
        {
            try
            {
                return DComprobantes.GetAll();
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        public static List<Comprobantes> GetById(TipoComprobantes tipo)
        {
            try
            {
                if (tipo == null || tipo.id <= 0) throw new Exception("tenés que seleccionar un tipo de comprobante válido"); //VALIDACION
                return DComprobantes.GetById(tipo);
            }
            catch (Exception e)
            {
                throw e;
            }
        }
        //PROBLEMAS CON ESTE METODO: EL METODO GETDTO ME ESTÁ FILTRANDO POR TIPO DE COMPROBANTE
        //ESTO QUIERE DECIR QUE EN PCOMPROBANTE, A LA HORA DE SELECCIONAR EL TIPO DE COMPROBANTE POR EL 
        //COMBOBOX, ME VA A MOSTRAR SOLAMENTE LOS COMPROBANTES QUE TENGO GUARDADOS EN ESE COMBOBOX
        //SOLUCIÓN: HACER UN MÉTODO QUE ME DEVUELVA TODOS LOS COMPROBANTES SIN ESE "FILTRO" POR TIPO DE COMPROBANTE
        public static List<DtoComprobantes> GetDto(TipoComprobantes tipo) //IMPLEMENTACIÓN DEL DTO
        {
            if (tipo == null) throw new Exception("tenés que seleccionar un tipo de comprobante válido");
            List<Comprobantes> comp = DComprobantes.GetById(tipo);
            List<DtoComprobantes> lista = new List<DtoComprobantes>();
            foreach (var item in comp)
            {
                DtoComprobantes dto = new DtoComprobantes
                {
                    Id = item.id,
                    Numero = item.numero,
                    Descripcion = item.descripcion,
                    Monto = item.monto,
                    Fecha = item.fecha,
                    TipoComprobante = item.tipoComprobante.descripcion
                };
                lista.Add(dto);
            }
            return lista;
        }
        public static List<DtoComprobantes> GetAllDto() //NUEVO MÉTODO SIN FILTROS
        {
            List<Comprobantes> comp = DComprobantes.GetAll();
            List<DtoComprobantes> listaDto = new List<DtoComprobantes>();

            foreach(var item in comp)
            {
                DtoComprobantes dto = new DtoComprobantes
                {
                    Id = item.id,
                    Numero = item.numero,
                    Descripcion = item.descripcion,
                    Monto = item.monto,
                    Fecha = item.fecha,
                    TipoComprobante = item.tipoComprobante.descripcion
                };
                listaDto.Add(dto);
            }
            return listaDto;
        }
    }
}
