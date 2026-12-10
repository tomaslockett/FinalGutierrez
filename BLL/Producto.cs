using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Producto
    {
        DAL.MP_Producto mapper = new DAL.MP_Producto();

        //public void Grabar(BE.Compra Compra)
        //{
        //    if (Compra.Id == 0)
        //    {
        //        mapper.Insertar(Compra);
        //    }
        //    else
        //    {
        //        mapper.Editar(Compra);
        //    }
        //}

        //public void Borrar(BE.Compra Compra)
        //{
        //    mapper.Borrar(Compra);
        //}

        public List<BE.Producto> Listar()
        {
            return mapper.Listar();
        }
    }
}
