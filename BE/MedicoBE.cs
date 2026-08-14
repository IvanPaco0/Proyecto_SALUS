using BE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BE
{
    public class MedicoBE:UsuarioBE
    {

        public string Especialidad { get; set; }
        public string Turno { get; set; }


        public MedicoBE(string dNI, string nombre, string apellido, string nombreUsuario, string password, string email, bool bloqueado, bool activo, string nombre_rol, string especialidad, string turno) : base(dNI, nombre, apellido, nombreUsuario, password, email, bloqueado, activo, nombre_rol)
        {
            Especialidad = especialidad;
            Turno = turno;
        }   
        
    }
}
