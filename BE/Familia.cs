using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BE
{
    public class Familia:IPermisoCompuesto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }

        private List<IPermisoCompuesto> _permiso_compuesto;

        public Familia(string codigo, string nombre)
        {
            Codigo = codigo;
            Nombre = nombre;
            _permiso_compuesto = new List<IPermisoCompuesto>();
        }

        public void AgregarHijo(IPermisoCompuesto compuesto)
        {
            _permiso_compuesto.Add(compuesto);
        }

        public List<IPermisoCompuesto> ListarTodoPermisosSimples()
        {
            var listapermisos = new List<IPermisoCompuesto>();
            foreach (IPermisoCompuesto item in _permiso_compuesto)
            {
                if (item is Patente)
                {
                    listapermisos.Add(item);
                }
                else
                {
                    listapermisos.AddRange(item.ListarTodoPermisosSimples());
                }
            }
            return listapermisos;
        }
        public void AgregarListaHijos(List<IPermisoCompuesto> listahijos)
        {
            try
            {
                _permiso_compuesto.AddRange(listahijos);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<IPermisoCompuesto> ListarTodo()
        {
            return _permiso_compuesto;
        }
    }
}
