using _012IP_BE;
using _012IP_DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BLL
{
    public class ReservaBLL
    {
        public ReservaBLL()
        {
            reservaDAL = new ReservaDAL();
        }
        ReservaDAL reservaDAL;
        public void RegistrarReserva(ReservaBE reservaBE)
        {
            reservaDAL.RegistrarReserva(reservaBE);
        }
        public List<ReservaBE> ListarTodasReservas()=>reservaDAL.ListarTodasLasReservas();
        public void CancelarReserva(string cod) => reservaDAL.CancelarReserva(cod);
        public void ReprogramarReserva(string cod, DateTime dt,string turno)=>reservaDAL.ReprogramarReserva(cod, dt,turno);
        public List<ReservaBE> Buscar(string text)
        {
            return reservaDAL.ListarTodasLasReservas().Where(x => x.CodigoTurno.StartsWith(text, StringComparison.Ordinal) || x.Turno.StartsWith(text, StringComparison.Ordinal) || x.PacienteDNI.StartsWith(text, StringComparison.Ordinal)).ToList();
        }
    }
}
