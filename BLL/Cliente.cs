using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Cliente
    {
        DAL.MP_Cliente mapper = new DAL.MP_Cliente();

        public void Grabar(BE.Cliente Cliente)
        {
            if (Cliente.Id == 0)
            {
                mapper.Insertar(Cliente);
            }
            else
            {
                mapper.Editar(Cliente);
            }
        }

        public void Borrar(BE.Cliente Cliente)
        {
            mapper.Borrar(Cliente);
        }

        public List<BE.Cliente> Listar()
        {
            return mapper.Listar();
        }



       
    }
}
