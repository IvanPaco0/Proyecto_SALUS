using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BE
{
    public class Patente:IPermisoCompuesto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        public Patente(string codigo, string nombre)
        {
            Codigo = codigo;
            Nombre = nombre;
        }

        public void AgregarHijo(IPermisoCompuesto compuesto)
        {
            throw new NotImplementedException();
        }

        public List<IPermisoCompuesto> ListarTodoPermisosSimples()
        {
            return new List<IPermisoCompuesto>() { this };

        }
        public override string ToString()
        {
            return Nombre;
        }

        public List<IPermisoCompuesto> ListarTodo()
        {
            return new List<IPermisoCompuesto>() { this };

        }
    }
}
