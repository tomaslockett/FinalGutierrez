using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class MP_Compra : Mapper<BE.Compra>
    {

        public override int Insertar(BE.Compra item)
        {
            acceso = new Acceso();
            acceso.Abrir();
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(acceso.CrearParametro("@id_producto", item.Producto.Id));
            parameters.Add(acceso.CrearParametro("@id_cliente", item.Cliente.Id));
            parameters.Add(acceso.CrearParametro("@cantidad", item.Cantidad));
            int res = acceso.Escribir("COMPRA_INSERTAR", parameters);
            acceso.Cerrar();
            return res;
        }

        public override List<BE.Compra> Listar()
        {
            List<BE.Compra> items = new List<BE.Compra>();
            acceso = new Acceso();
            acceso.Abrir();
            DataTable dt = acceso.Leer("LISTAR_COMPRAS");
            acceso.Cerrar();
            foreach (DataRow dr in dt.Rows)
            {
                BE.Compra item = new BE.Compra();
                item.Id = int.Parse(dr["ID_COMPRA"].ToString());
                item.Cliente  = new BE.Cliente() { 
                    Id = int.Parse(dr["ID_CLIENTE"].ToString())
                };
                item.Producto = new BE.Producto()
                {
                    Id = int.Parse(dr["ID_PRODUCTO"].ToString())
                };
                item.Cantidad = int.Parse(dr["CANTIDAD"].ToString());

                items.Add(item);
            }

            return items;
        }

        public override BE.Compra ObtenerUno(BE.Compra item)
        {
            throw new NotImplementedException();
        }

        public override int Editar(Compra item)
        {
            throw new NotImplementedException();
        }

        public override int Borrar(Compra item)
        {
            throw new NotImplementedException();
        }
    }
}
