using DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using _012IP_BE;
using BE;

namespace _012IP_DAL
{
    public class PacienteDAL:_012IP_AbstractDAL<PacienteBE>
    {
        public PacienteDAL() : base() { }
        public void RegistrarPaciente(PacienteBE paciente)
        {
            try
            {
                _sqlcommand.CommandText = "INSERT INTO Paciente (Nombre, Apellido, DNI, FechaNacimiento, Genero, Email, Telefono) " +
                          "VALUES (@nombre, @apellido, @dni, @fechanacimiento, @genero, @email, @telefono)";
                _sqlcommand.Parameters.AddWithValue("@nombre", paciente.Nombre);
                _sqlcommand.Parameters.AddWithValue("@apellido", paciente.Apellido);
                _sqlcommand.Parameters.AddWithValue("@dni", paciente.DNI);
                _sqlcommand.Parameters.AddWithValue("@fechanacimiento", paciente.FechaNacimiento);
                _sqlcommand.Parameters.AddWithValue("@genero", paciente.Genero);
                _sqlcommand.Parameters.AddWithValue("@email", paciente.Email);
                _sqlcommand.Parameters.AddWithValue("@telefono", paciente.Telefono);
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
        public PacienteBE ObtenerPorDNI(string dni)
        {
            try
            {
                _sqlcommand.CommandText = "SELECT * FROM Paciente WHERE DNI = @dni;";
                _sqlcommand.Parameters.AddWithValue("@dni", dni);
                _sqlserver.Open();
                using (var reader = _sqlcommand.ExecuteReader())
                {
                    if (reader.Read()) 
                    {
                        return new PacienteBE(reader.GetString(0),reader.GetString(1), reader.GetString(2), reader.GetDateTime(3), reader.GetString(4), reader.GetString(5), reader.GetDecimal(6));
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close ();
            }
        }
        public List<PacienteBE> ListarPaciente()
        {
            try
            {
                _sqlcommand.CommandText = "SELECT * FROM Paciente;";
                _sqlserver.Open();
                var reader = _sqlcommand.ExecuteReader();

                var list = new List<PacienteBE>();
                while (reader.Read())
                {
                    list.Add(new PacienteBE(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetDateTime(3), reader.GetString(4), reader.GetString(5), reader.GetDecimal(6)));
                }
                return list;
            }
            catch (Exception ex)
            {
                throw;
            }
            finally
            {
                _sqlcommand.Parameters.Clear();
                _sqlserver.Close();
            }
        }
        
    }
}
