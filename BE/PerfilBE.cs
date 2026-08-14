using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BE
{
    public class PerfilBE
    {
        public int PerfilID { get; set; }

        public string Nombre { get; set; }

        public List<IPermisoCompuesto> Permisos { get; set; }
    }
}
