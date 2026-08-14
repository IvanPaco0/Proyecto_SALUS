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
    public class FamiliaDAL:_012IP_AbstractDAL<Familia>
    {
        public FamiliaDAL() : base()
        {
        }

        public void Eliminar(string id)
        {
            try
            {
                _sqlcommand.CommandText = "DELETE FROM Perfil_Permiso WHERE PermisoID = @idfamilia DELETE FROM Permiso_Compuesto WHERE PermisoID_Padre=@idfamilia OR PermisoID_Hijo= @idfamilia;DELETE FROM Permiso WHERE PermisoID =@idfamilia";
                _sqlcommand.Parameters.AddWithValue("@idfamilia", id);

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
        public void EliminarFamiliaDeFamilia(string id)
        {
            try
            {
                _sqlcommand.CommandText = "DELETE FROM Perfil_Permiso WHERE PermisoID = @idfamilia DELETE FROM Permiso_Compuesto WHERE PermisoID_Padre=@idfamilia OR PermisoID_Hijo= @idfamilia;";
                _sqlcommand.Parameters.AddWithValue("@idfamilia", id);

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

        public void EliminarPermisoDeFamilia(string idfamilia, string idpermiso)
        {
            try
            {
                _sqlcommand.CommandText = "DELETE FROM Permiso_Compuesto WHERE PermisoID_Padre = @idfamilia AND PermisoID_Hijo=@idpermiso";
                _sqlcommand.Parameters.AddWithValue("@idfamilia", idfamilia);
                _sqlcommand.Parameters.AddWithValue("@idpermiso", idpermiso);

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

        public List<Familia> ListarTodo()
        {
            try
            {
                _sqlcommand.CommandText = "SELECT * FROM Permiso WHERE EsCompuesto=1";
                _sqlserver.Open();
                var reader = _sqlcommand.ExecuteReader();
                var listfamilia = new List<Familia>();

                while (reader.Read())
                {
                    var familia = new Familia(reader.GetString(0), reader.GetString(1));
                    familia.AgregarListaHijos(MappearFamiliasCompuestas(familia.Codigo));
                    listfamilia.Add(familia);


                }

                return listfamilia;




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
        private List<IPermisoCompuesto> MappearFamiliasCompuestas(string id_familia)
        {
            var datatable = new DataTable();
            var sql = new SqlConnection(_sqlserver.ConnectionString);
            var cmd = new SqlCommand("SELECT pm.PermisoID,pm.Nombre,pm.EsCompuesto FROM Permiso p INNER JOIN Permiso_Compuesto pc ON p.PermisoID=pc.PermisoID_Padre INNER JOIN Permiso pm on pc.PermisoID_Hijo = pm.PermisoID WHERE p.PermisoID=@idfamilia;", sql);
            
            cmd.Parameters.AddWithValue("@idfamilia", id_familia);

            var adap = new SqlDataAdapter(cmd);

            adap.Fill(datatable);

            var lista_hijos = new List<IPermisoCompuesto>();

            foreach (DataRow item in datatable.Rows)
            {
                if (item.Field<bool>(2))
                {

                    var familia = new Familia(item.Field<string>(0), item.Field<string>(1));

                    familia.AgregarListaHijos(MappearFamiliasCompuestas(familia.Codigo));
                    lista_hijos.Add(familia);

                }
                else
                {
                    lista_hijos.Add(new Patente(item.Field<string>(0), item.Field<string>(1)));

                }


            }
            return lista_hijos;
        }


        public void Registrar(Familia entity)
        {
            try
            {
                try
                {
                    _sqlcommand.CommandText = "INSERT INTO Permiso VALUES (@idfamilia,@nombre,1);";
                    _sqlcommand.Parameters.AddWithValue("@idfamilia", entity.Codigo);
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
                    _sqlserver.Close();
                    _sqlcommand.Parameters.Clear();
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void AgregarPermisoEnFamilia(string idfamilia, string idpermiso)
        {
            try
            {
                _sqlcommand.CommandText = "INSERT INTO Permiso_Compuesto VALUES (@idfamilia,@idpermiso)";
                _sqlcommand.Parameters.AddWithValue("@idfamilia", idfamilia);
                _sqlcommand.Parameters.AddWithValue("@idpermiso", idpermiso);

                _sqlserver.Open();

                _sqlcommand.ExecuteNonQuery();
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
        public int CantidadDeFamilias()
        {
            try
            {
                _sqlcommand.CommandText = "SELECT COUNT(*) FROM Permiso WHERE Permiso.EsCompuesto = 1;";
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
                _sqlserver.Close();
                _sqlcommand.Parameters.Clear();
            }
        }
        public int CantidadPerfilesAsociados(string idfamilia)
        {

            try
            {
                _sqlcommand.CommandText = "SELECT COUNT(*) FROM Permiso p INNER JOIN Perfil_Permiso pp ON p.PermisoID= pp.PermisoID WHERE p.PermisoID = @idfamilia";
                _sqlcommand.Parameters.AddWithValue("@idfamilia", idfamilia);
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
                _sqlserver.Close();
                _sqlcommand.Parameters.Clear();
            }
        }

        public int ContarReferenciasPermisoCompuesto(string idfamilia)
        {

            try
            {
                _sqlcommand.CommandText = $"SELECT COUNT(*) FROM Permiso_Compuesto WHERE PermisoID_Hijo = '{idfamilia}' or PermisoID_Padre = '{idfamilia}'";
                _sqlserver.Open();
                SqlDataReader reader = _sqlcommand.ExecuteReader();
                reader.Read();

                return reader.GetInt32(0);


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


    }
}

