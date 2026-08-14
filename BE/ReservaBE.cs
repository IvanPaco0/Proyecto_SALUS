using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BE
{
    public class ReservaBE
    {
        public string CodigoTurno { get; set; }
        public string PacienteDNI { get; set; }
        public string MedicoDNI { get; set; }
        public string Especialidad { get; set; }
        public DateTime Fecha { get; set; }
        public string Turno { get; set; }
        public string Estado { get; set; }


        public ReservaBE(string codigoTurno, string pacienteDNI, string medicoDNI,
                         string especialidad, DateTime fecha, string turno, string estado)
        {
            CodigoTurno = codigoTurno;
            PacienteDNI = pacienteDNI;
            MedicoDNI = medicoDNI;
            Especialidad = especialidad;
            Fecha = fecha;
            Turno = turno;
            Estado = estado;
        }
    }
}
