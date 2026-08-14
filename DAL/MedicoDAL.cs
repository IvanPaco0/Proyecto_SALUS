using _012IP_BE;
using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_DAL
{
    public class MedicoDAL:_012IP_AbstractDAL<MedicoBE>
    {
        public MedicoDAL()
        {
            
        }
        public void _012IP_AltaMedico(string dni, string especialidad, string turno)
        {
            try
            {
                _sqlcommand.CommandText = "INSERT INTO Medico (DNI, Especialidad, Turno) " +
                                          "VALUES (@dni, @especialidad, @turno);";

                _sqlcommand.Parameters.AddWithValue("@dni", dni);
                _sqlcommand.Parameters.AddWithValue("@especialidad", especialidad);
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
        public void _012IP_BajaMedico(string dni)
        {
            try
            {
                _sqlcommand.CommandText = "DELETE FROM Medico WHERE DNI = @dni;";

                _sqlcommand.Parameters.AddWithValue("@dni", dni);

                _sqlserver.Open();
                _sqlcommand.ExecuteNonQuery();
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
        public bool ExisteMedicoAlta(string dni)
        {
            try
            {
                _sqlcommand.CommandText = "SELECT DNI FROM Medico WHERE DNI = @dni";
                _sqlcommand.Parameters.AddWithValue("@dni", dni);

                _sqlserver.Open();
                using (var reader = _sqlcommand.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        
                        return !reader.IsDBNull(0);
                    }
                    else
                    {
                        return false;
                    }
                }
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
        public List<MedicoBE> ListarMedico()
        {
            try
            {
                _sqlcommand.CommandText = "SELECT \r\n    u.DNI,\r\n    u.Nombre,\r\n    u.Apellido,\r\n    u.UserName,\r\n    u.Password,\r\n    u.Email,\r\n    u.Bloqueado,\r\n    u.Activo,\r\n    " +
                    "p.Nombre AS Perfil,\r\n    m.Especialidad,\r\n    m.Turno\r\nFROM Usuario u\r\nINNER JOIN Perfil p ON u.Perfil_ID = p.Perfil_ID\r\nINNER JOIN Medico m ON u.DNI = m.DNI;";
                _sqlserver.Open();
                var reader = _sqlcommand.ExecuteReader();

                var list = new List<MedicoBE>();
                while (reader.Read())
                {
                    list.Add(new MedicoBE(reader.GetString(0),reader.GetString(1),reader.GetString(2),reader.GetString(3),
                        reader.GetString(4), reader.GetString(5), reader.GetBoolean(6),reader.GetBoolean(7),reader.GetString(8),
                        reader.GetString(9), reader.GetString(10)));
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
