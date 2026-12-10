using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class Compra
    {
        DAL.MP_Compra mapper = new DAL.MP_Compra();
        BLL.Cliente gestorClientes = new BLL.Cliente();
        BLL.Producto gestorProductos = new BLL.Producto();

        public void Grabar(BE.Compra Compra)
        {
            if (Compra.Id == 0)
            {
                mapper.Insertar(Compra);
            }
            else
            {
                mapper.Editar(Compra);
            }
        }

        public void Borrar(BE.Compra Compra)
        {
            mapper.Borrar(Compra);
        }

        public List<BE.Compra> Listar()
        {
            List<BE.Compra> compras = mapper.Listar();

            List<BE.Cliente> clientes = gestorClientes.Listar();
            List<BE.Producto> productos = gestorProductos.Listar();

            foreach (BE.Compra compra in compras)
            {
                BE.Producto producto = productos.Find(x => x.Id == compra.Producto.Id);
                BE.Cliente cliente = clientes.Find(x => x.Id == compra.Cliente.Id);
                compra.Producto = producto;
                compra.Cliente = cliente;
            }

            return compras;

            //BLL.Producto.
        }


        public List<BE.Compra> ListarComprasCliente(BE.Cliente cliente)
        {
            List<BE.Compra> compras = Listar();

            compras = compras.Where( compra => compra.Cliente.Id == cliente.Id).ToList();

            return compras;
        }
    }
}
