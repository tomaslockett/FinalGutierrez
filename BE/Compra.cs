using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Compra
    {

        public int Id { get; set; }

        public Producto Producto { get; set; }

        public Cliente Cliente { get; set; }

        public int Cantidad { get; set; }

        public Compra() { }
    }
}
