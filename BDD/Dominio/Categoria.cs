using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Descripcion { get; set; }
        public override string ToString() // Esto sirve para poder mostrar la descripcion y que no se muestre el nombre del objeto.
        {
            return Descripcion;
        }
    }
}
