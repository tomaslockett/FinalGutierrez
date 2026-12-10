using System.Collections.Generic;

namespace BE
{
    public class Cliente
    {

        public int Id { get; set; }
        public string Nombre { get; set; }

        //public List<Compra> Compras { get; set; }


        public override string ToString()
        {
            return Nombre;
        }
    }
}
