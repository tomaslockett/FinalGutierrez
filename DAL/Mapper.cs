using System.Collections.Generic;

namespace DAL
{
    public abstract class Mapper<T>
    {
        internal Acceso acceso;

        public abstract int Insertar(T item);
        public abstract int Editar(T item);
        public abstract int Borrar(T item);
        public abstract List<T> Listar();

        public abstract T ObtenerUno(T item);
    }
}
