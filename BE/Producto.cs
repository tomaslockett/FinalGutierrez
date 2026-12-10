using System;

namespace BE
{
    public class Producto
    {
        public int Id { get; set; }

        public string Nombre { get ; set; }

        public float Precio { get; set; }

        public Producto() { }

        //public override string ToString()
        //{
        //    return $"Tipo: {Tipo}, FechaRegistro:{FechaRegistro}, FechaValidez: {FechaValidez}, DNI Cliente: {Cliente.Dni}, Monto: {Monto}";
        //}

        public override string ToString()
        {
            return Nombre;
        }
    }
}
