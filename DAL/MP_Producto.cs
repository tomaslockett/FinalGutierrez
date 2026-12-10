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
    public class MP_Producto : Mapper<BE.Producto>
    {

        public override List<BE.Producto> Listar()
        {
            List<BE.Producto> items = new List<BE.Producto>();
            acceso = new Acceso();
            acceso.Abrir();
            DataTable dt = acceso.Leer("LISTAR_PRODUCTOS");
            acceso.Cerrar();
            foreach (DataRow dr in dt.Rows)
            {
                BE.Producto item = new BE.Producto();
                item.Id = int.Parse(dr["ID_PRODUCTO"].ToString());
                item.Precio = float.Parse(dr["PRECIO"].ToString());
                item.Nombre = dr["NOMBRE"].ToString();
                items.Add(item);
            }

            return items;
        }

        public override BE.Producto ObtenerUno(BE.Producto item)
        {
            throw new NotImplementedException();
        }

        public override int Editar(Producto item)
        {
            throw new NotImplementedException();
        }

        public override int Borrar(Producto item)
        {
            throw new NotImplementedException();
        }

        public override int Insertar(Producto item)
        {
            throw new NotImplementedException();
        }
    }
}
