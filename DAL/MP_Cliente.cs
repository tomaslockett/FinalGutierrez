using BE;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class MP_Cliente : Mapper<BE.Cliente>
    {

        public override int Borrar(BE.Cliente item)
        {
            acceso = new Acceso();
            acceso.Abrir();
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(acceso.CrearParametro("@id", item.Id));
            int res = acceso.Escribir("CLIENTE_BORRAR", parameters);
            acceso.Cerrar();
            return res;
        }

        public override int Editar(BE.Cliente item)
        {
            acceso = new Acceso();
            acceso.Abrir();
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(acceso.CrearParametro("@id", item.Id));
            parameters.Add(acceso.CrearParametro("@nombre", item.Nombre));
            int res = acceso.Escribir("CLIENTE_EDITAR", parameters);
            acceso.Cerrar();
            return res;
        }

        public override int Insertar(BE.Cliente item)
        {
            acceso = new Acceso();
            acceso.Abrir();
            List<SqlParameter> parameters = new List<SqlParameter>();
            parameters.Add(acceso.CrearParametro("@nombre", item.Nombre));
            int res = acceso.Escribir("CLIENTE_INSERTAR", parameters);
            acceso.Cerrar();
            return res;
        }

        public override List<BE.Cliente> Listar()
        {
            List<BE.Cliente> items = new List<BE.Cliente>();
            acceso = new Acceso();
            acceso.Abrir();
            DataTable dt = acceso.Leer("CLIENTE_LISTAR");
            acceso.Cerrar();
             foreach (DataRow dr in dt.Rows)
            {
                BE.Cliente item = new BE.Cliente();
                item.Id = int.Parse(dr["ID"].ToString());
                item.Nombre = dr["NOMBRE"].ToString();
                items.Add(item);
            }

            return items;
        }

        public override Cliente ObtenerUno(Cliente item)
        {
            throw new NotImplementedException();
        }
    }
}
