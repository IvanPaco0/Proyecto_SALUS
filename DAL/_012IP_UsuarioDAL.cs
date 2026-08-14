using BE;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data;
using Security_and_Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace DAL
{

    public class _012IP_UsuarioDAL : _012IP_AbstractDAL<UsuarioBE>
    {
        public _012IP_UsuarioDAL() : base()
        {
        }
        public void _012IP_Registrar(UsuarioBE entity)
        {
            try
            {
                _sqlcommand.CommandText = @"INSERT INTO Usuario (DNI, Nombre, Apellido, UserName, Password, Email, Bloqueado, Activo, IntentoFallido, Perfil_Id)
                                            SELECT @dni, @nombre, @apellido, @username, @password, @email, 0, 1, 0, p.Perfil_ID
                                            FROM Perfil p
                                            WHERE p.Nombre = @rol;";

                _sqlcommand.Parameters.AddWithValue("@dni", entity.DNI);
                _sqlcommand.Parameters.AddWithValue("@nombre", entity.Nombre);
                _sqlcommand.Parameters.AddWithValue("@apellido", entity.Apellido);
                _sqlcommand.Parameters.AddWithValue("@username", entity.Username);
                _sqlcommand.Parameters.AddWithValue("@password", entity.Password);
                _sqlcommand.Parameters.AddWithValue("@email", entity.Email);
                _sqlcommand.Parameters.AddWithValue("@rol", entity.Rol);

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
        public UsuarioBE _012IP_ObtenerPorNombreUsuario(string username)
        {
            try
            {
                //_sqlcommand.CommandText = "SELECT DNI, Nombre, Apellido, Username ,Password, Email, Bloqueado, Activo FROM Usuario WHERE Username = @username";
                _sqlcommand.CommandText = "select us.DNI,us.Nombre,us.Apellido,us.UserName,us.Password,us.Email,us.Bloqueado,us.Activo, p.Nombre from Usuario us " +
                                            "inner join Perfil p on us.Perfil_ID= p.Perfil_ID where us.UserName=@username;";
                _sqlcommand.Parameters.AddWithValue("@username", username);

                _sqlserver.Open();
                using (var reader = _sqlcommand.ExecuteReader())
                {
                    if (reader.Read())
                    {


                        return new UsuarioBE(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                            reader.GetString(4), reader.GetString(5), reader.GetBoolean(6), reader.GetBoolean(7), reader.GetString(8));

                    }

                }
                return null;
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
        public int _012IP_ObtenerIntentosFallidos(string dni)
        {
            try
            {
                _sqlcommand.CommandText = "select Usuario.IntentoFallido from Usuario where DNI=@dni;";
                _sqlcommand.Parameters.AddWithValue("@dni", dni);
                _sqlserver.Open();
                var reader = _sqlcommand.ExecuteReader();

                if (reader.Read()) return reader.GetInt32(0);
                else return 0;
            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                _sqlserver.Close();
                _sqlcommand.Parameters.Clear();
            }
        }
        public void _012IP_SumarIntentoFallido(string username)
        {

            try
            {
                _sqlcommand.CommandText = "update Usuario set IntentoFallido= IntentoFallido+1 where UserName= @username;";
                _sqlcommand.Parameters.AddWithValue("@username", username);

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
        public void _012IP_BloquearUsuario(string username)
        {
            try
            {
                _sqlcommand.CommandText = "update Usuario set Bloqueado = 1 where UserName=@username;";
                _sqlcommand.Parameters.AddWithValue("@username", username);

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
        public void _012IP_ReiniciarIntentos(string username)
        {
            try
            {
                _sqlcommand.CommandText = "Update Usuario set IntentoFallido=0 where UserName= @username;";
                _sqlcommand.Parameters.AddWithValue("@username", username);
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
        public void _012IP_CambiarClave(string dni, string ClaveNueva)
        {
            try
            {
                _sqlcommand.CommandText = "Update Usuario set Password = @nuevaClave where DNI = @dni";
                _sqlcommand.Parameters.AddWithValue("@nuevaClave", ClaveNueva);
                _sqlcommand.Parameters.AddWithValue("@dni", dni);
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
        public UsuarioBE _012IP_BuscarAUsuarioPorDNI(string _dni)
        {
            try
            {
               
                _sqlcommand.CommandText = "select us.DNI,us.Nombre,us.Apellido,us.UserName,us.Password,us.Email,us.Bloqueado,us.Activo, p.Nombre from Usuario us " +
                    "inner join Perfil p on us.Perfil_ID= p.Perfil_ID where us.DNI=@dni;";
                _sqlcommand.Parameters.AddWithValue("@dni", _dni);

                _sqlserver.Open();
                using (var reader = _sqlcommand.ExecuteReader())
                {
                    if (reader.Read())
                    {


                        return new UsuarioBE(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                            reader.GetString(4), reader.GetString(5), reader.GetBoolean(6), reader.GetBoolean(7), reader.GetString(8));

                    }

                }
                return null;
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
        public void _012IP_DesbloquearUsuario(string _dni,string nuevaClaveHash)
        {
            try
            {
                _sqlcommand.CommandText = @"UPDATE Usuario SET Bloqueado = 0, Password = @password, IntentoFallido = 0 WHERE DNI = @dni;";

                _sqlcommand.Parameters.AddWithValue("@dni", _dni);
                _sqlcommand.Parameters.AddWithValue("@password", nuevaClaveHash);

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
        public List<UsuarioBE> _012IP_listarTodosLosUsuarios()
        {
            try
            {
                _sqlcommand.CommandText = @"select us.DNI,us.Nombre,us.Apellido,us.UserName,us.Password,us.Email,us.Bloqueado,us.Activo, p.Nombre from Usuario us inner join Perfil p on us.Perfil_ID= p.Perfil_ID;";
                _sqlserver.Open();
                var reader = _sqlcommand.ExecuteReader();
                var Usuariolst = new List<UsuarioBE>();
                while (reader.Read())
                {
                    Usuariolst.Add(new UsuarioBE(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
                            reader.GetString(4), reader.GetString(5), reader.GetBoolean(6), reader.GetBoolean(7), reader.GetString(8)));
                }
                return Usuariolst;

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
        public void _012IP_Modificar(string id, UsuarioBE UserNew)
        {
            try
            {
                _sqlcommand.CommandText = @"UPDATE Usuario SET DNI = @dninuevo,  Nombre = @nombre,  Apellido = @apellido,  UserName = @username, Email = @email, 
                                            Perfil_Id = (SELECT Perfil_ID FROM Perfil WHERE Nombre = @rol)
                                            WHERE DNI = @dni;";
                _sqlcommand.Parameters.AddWithValue("@dni", id);
                _sqlcommand.Parameters.AddWithValue("@dninuevo", UserNew.DNI);
                _sqlcommand.Parameters.AddWithValue("@nombre", UserNew.Nombre);
                _sqlcommand.Parameters.AddWithValue("@apellido", UserNew.Apellido);
                _sqlcommand.Parameters.AddWithValue("@username", UserNew.Username);
                _sqlcommand.Parameters.AddWithValue("@email", UserNew.Email);
                _sqlcommand.Parameters.AddWithValue("@rol", UserNew.Rol);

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
        public void _012IP_EliminarLogico(string _dni)
        {
            try
            {
                _sqlcommand.CommandText = "update Usuario set Activo = 0 where DNI=@dni;";
                _sqlcommand.Parameters.AddWithValue("@dni", _dni);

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

        }
}
