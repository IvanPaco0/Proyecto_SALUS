using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BE
{
    public interface IPermisoCompuesto
    {
        string Codigo { get; set; }
        string Nombre { get; set; }

        List<IPermisoCompuesto> ListarTodoPermisosSimples();
        List<IPermisoCompuesto> ListarTodo();

        void AgregarHijo(IPermisoCompuesto compuesto);
    }
}
