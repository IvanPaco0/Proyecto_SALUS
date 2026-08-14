using _012IP_BE;
using _012IP_DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BLL
{
    public class MedicoBLL
    {
        public MedicoBLL()
        {
            medicoDal = new MedicoDAL();
        }
        MedicoDAL medicoDal;
        public void _012IP_AltaMedico(string dni, string especialidad, string turno)
        {
            medicoDal._012IP_AltaMedico(dni, especialidad, turno);
        }
        public void _012IP_BajaMedico(string dni)=>medicoDal._012IP_BajaMedico(dni);
        public bool ExisteMedicoAlta(string dni) => medicoDal.ExisteMedicoAlta(dni);
        public List<MedicoBE> ListarMedico()=>medicoDal.ListarMedico();
        public List<MedicoBE> Buscar(string txt)
        {
            return medicoDal.ListarMedico().Where(x => x.DNI.StartsWith(txt,StringComparison.Ordinal)||x.Nombre.StartsWith(txt,StringComparison.Ordinal)||x.Especialidad.StartsWith(txt,StringComparison.Ordinal)||x.Turno.StartsWith(txt,StringComparison.Ordinal)).ToList();
        }
    }
}
