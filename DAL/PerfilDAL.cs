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
    public class PerfilDAL:_012IP_AbstractDAL<PerfilBE>
    {
        public PerfilDAL() : base() { }
        public void Registrar(PerfilBE entity)
        {
            try
            {
                _sqlcommand.CommandText = "INSERT INTO Perfil VALUES (@nombre, null)";
                _sqlcommand.Parameters.AddWithValue("@nombre", entity.Nombre);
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
        public void Eliminar(string id)
        {
            try
            {
                _sqlcommand.CommandText = "DELETE FROM Perfil_Permiso WHERE Perfil_ID = @idperfil; DELETE FROM Perfil WHERE Perfil_ID = @idperfil";
                _sqlcommand.Parameters.AddWithValue("@idperfil", id);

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
        public void AgregarPermisosEnPerfil(string idperfil, List<IPermisoCompuesto> permisos_compuestos)
        {

            try
            {

                _sqlcommand.CommandText = "INSERT INTO Perfil_Permiso VALUES (@idperfil, @idpermiso)";
                _sqlserver.Open();

                foreach (IPermisoCompuesto item in permisos_compuestos)
                {
                    _sqlcommand.Parameters.AddWithValue("@idperfil", idperfil);
                    _sqlcommand.Parameters.AddWithValue("@idpermiso", item.Codigo);
                    _sqlcommand.ExecuteNonQuery();
                    _sqlcommand.Parameters.Clear();
                }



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
        public void AsignarPerfilUsuario(string idperfil, string dni)
        {
            try
            {
                _sqlcommand.CommandText = "UPDATE Usuario SET Perfil_ID = @idperfil WHERE DNI = @dni;";
                _sqlcommand.Parameters.AddWithValue("@idperfil", idperfil);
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
        public void QuitarPermisoPerfil(string id_perfil, string codigo_permiso)
        {
            try
            {
                _sqlcommand.CommandText = "DELETE FROM Perfil_Permiso WHERE Perfil_ID = @idperfil AND PermisoID = @idpermiso ";
                _sqlcommand.Parameters.AddWithValue("@idperfil", id_perfil);
                _sqlcommand.Parameters.AddWithValue("@idpermiso", codigo_permiso);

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
        public int CantidadUsuariosAsociados(string idperfil)
        {
            try
            {
                _sqlcommand.CommandText = "SELECT COUNT(*) FROM Perfil p INNER JOIN Usuario u ON p.Perfil_ID = u.Perfil_ID WHERE p.Perfil_ID = @idperfil";
                _sqlcommand.Parameters.AddWithValue("@idperfil", idperfil);

                _sqlserver.Open();
                var reader = _sqlcommand.ExecuteReader();

                reader.Read();

                return reader.GetInt32(0);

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
        public List<PerfilBE> ListarTodo()
        {
            try
            {
                _sqlcommand.CommandText = "SELECT * FROM Perfil";
                _sqlserver.Open();

                var reader = _sqlcommand.ExecuteReader();
                var listaperfil = new List<PerfilBE>();
                while (reader.Read())
                {
                    listaperfil.Add(new PerfilBE() { PerfilID = reader.GetInt32(0), Nombre = reader.GetString(1) });


                }
                return listaperfil;

            }
            catch (Exception ex)
            {

                throw ex;
            }
            finally
            {
                _sqlserver.Close();
            }
        }
        public PerfilBE ObtenerPorID(string id)
        {
            try
            {
                _sqlcommand.CommandText = "SELECT Perfil_ID, Nombre FROM Perfil WHERE Perfil_ID = @idperfil;";
                _sqlcommand.Parameters.AddWithValue("@idperfil", id);
                _sqlserver.Open();

                var reader = _sqlcommand.ExecuteReader();
                if (reader.Read())
                {
                    return new PerfilBE() { PerfilID = reader.GetInt32(0), Nombre = reader.GetString(1) };


                }
                else return null;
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
        public PerfilBE ObtenerPerfilPorNombre(string nombre)
        {
            try
            {
                _sqlcommand.CommandText = "SELECT * FROM Perfil WHERE Nombre = @nombre;";
                _sqlcommand.Parameters.AddWithValue("@nombre", nombre);
                _sqlserver.Open();

                var reader = _sqlcommand.ExecuteReader();
                if (reader.Read())
                {
                    return new PerfilBE() { PerfilID = reader.GetInt32(0), Nombre = reader.GetString(1) };


                }
                else return null;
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
        public List<IPermisoCompuesto> ObtenerPermisosPerfil(string idperfil)
        {
            try
            {
                _sqlcommand.CommandText = "SELECT pm.PermisoID,pm.Nombre,pm.EsCompuesto FROM Perfil p INNER JOIN Perfil_Permiso pp on p.Perfil_ID= pp.Perfil_ID INNER JOIN Permiso pm on pp.PermisoID = pm.PermisoID WHERE p.Perfil_ID = @idperfil";
                _sqlcommand.Parameters.AddWithValue("@idperfil", int.Parse(idperfil));
                _sqlserver.Open();

                SqlDataReader reader = _sqlcommand.ExecuteReader();

                var listpermisos = new List<IPermisoCompuesto>();
                while (reader.Read())
                {
                    //Si no es compuesto (PermisoSimple)
                    if (!reader.GetBoolean(2))
                    {
                        listpermisos.Add(new Patente(reader.GetString(0), reader.GetString(1)));


                    }
                    else
                    {

                        string id_familia = reader.GetString(0);
                        var fam = new Familia(id_familia, reader.GetString(1));
                        fam.AgregarListaHijos(MappearFamiliaCompuestas(id_familia));
                        listpermisos.Add(fam);
                    }



                }



                return listpermisos;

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
        private List<IPermisoCompuesto> MappearFamiliaCompuestas(string idfamilia)
        {

            var datatable = new DataTable();
            var sql = new SqlConnection(_sqlserver.ConnectionString);
            var cmd = new SqlCommand("SELECT pm.PermisoID,pm.Nombre,pm.EsCompuesto FROM Permiso p INNER JOIN Permiso_Compuesto pc ON p.PermisoID =pc.PermisoID_Padre INNER JOIN Permiso pm ON pc.PermisoID_Hijo = pm.PermisoID WHERE p.PermisoID = @idfamilia;", sql);

            cmd.Parameters.AddWithValue("@idfamilia", idfamilia);

            var adap = new SqlDataAdapter(cmd);

            adap.Fill(datatable);

            var lista_hijos = new List<IPermisoCompuesto>();

            foreach (DataRow item in datatable.Rows)
            {
                if (item.Field<bool>(2))
                {

                    var familia = new Familia(item.Field<string>(0), item.Field<string>(1));

                    familia.AgregarListaHijos(MappearFamiliaCompuestas(familia.Codigo));
                    lista_hijos.Add(familia);

                }
                else
                {
                    lista_hijos.Add(new Patente(item.Field<string>(0), item.Field<string>(1)));

                }


            }
            return lista_hijos;


        }
    }
}
