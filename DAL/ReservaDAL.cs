using _012IP_BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_DAL
{
    public class ReservaDAL : _012IP_AbstractDAL<ReservaBE>
    {
        public bool RegistrarReserva(ReservaBE reserva)
        {
            try
            {
                _sqlcommand.CommandText = @"
                        INSERT INTO Reserva (CodigoTurno, PacienteDNI, MedicoDNI, Especialidad, Fecha, Turno, Estado)
                        VALUES (@codigoTurno, @pacienteDNI, @medicoDNI, @especialidad, @fecha, @turno, @estado)";

                _sqlcommand.Parameters.AddWithValue("@codigoTurno", reserva.CodigoTurno);
                _sqlcommand.Parameters.AddWithValue("@pacienteDNI", reserva.PacienteDNI);
                _sqlcommand.Parameters.AddWithValue("@medicoDNI", reserva.MedicoDNI);
                _sqlcommand.Parameters.AddWithValue("@especialidad", reserva.Especialidad);
                _sqlcommand.Parameters.AddWithValue("@fecha", reserva.Fecha);
                _sqlcommand.Parameters.AddWithValue("@turno", reserva.Turno);
                _sqlcommand.Parameters.AddWithValue("@estado", reserva.Estado);

                _sqlserver.Open();
                int filasAfectadas = _sqlcommand.ExecuteNonQuery();

                return filasAfectadas > 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                if (_sqlserver.State == System.Data.ConnectionState.Open)
                    _sqlserver.Close();
            }
        }
        public void CancelarReserva(string cod)
        {

            try
            {
                _sqlcommand.CommandText = "update Reserva set Estado = 'Cancelado' where CodigoTurno = @codigo;";
                _sqlcommand.Parameters.AddWithValue("@codigo", cod);

                _sqlserver.Open();
                _sqlcommand.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }

        }
        public void ReprogramarReserva(string cod, DateTime dt, string turno)
        {
            try
            {
                _sqlcommand.CommandText = "update Reserva set Fecha = @fecha , Estado = 'Reprogramado', Turno = @turno where CodigoTurno = @codigo;";
                _sqlcommand.Parameters.AddWithValue("@codigo", cod);
                _sqlcommand.Parameters.AddWithValue("@fecha", dt);
                _sqlcommand.Parameters.AddWithValue("@turno", turno);

                _sqlserver.Open();
                _sqlcommand.ExecuteNonQuery();


            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }
        }
        public List<ReservaBE> ListarTodasLasReservas()
        {
            List<ReservaBE> listaReservas = new List<ReservaBE>();

            try
            {
                _sqlcommand.CommandText = @"
                    SELECT CodigoTurno, PacienteDNI, MedicoDNI, Especialidad, Fecha, Turno, Estado 
                    FROM Reserva 
                    ORDER BY Fecha, Turno";

                _sqlserver.Open();
                SqlDataReader reader = _sqlcommand.ExecuteReader();

                while (reader.Read())
                {
                    ReservaBE reserva = new ReservaBE(
                       reader.GetString("CodigoTurno"),
                       reader.GetString("PacienteDNI"),
                       reader.GetString("MedicoDNI"),
                       reader.GetString("Especialidad"),
                       reader.GetDateTime("Fecha"),
                       reader.GetString("Turno"),
                       reader.GetString("Estado")
                   );

                    listaReservas.Add(reserva);
                }

                reader.Close();
                return listaReservas;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (_sqlserver.State == System.Data.ConnectionState.Open)
                    _sqlserver.Close();
            }
        }

    }
}

