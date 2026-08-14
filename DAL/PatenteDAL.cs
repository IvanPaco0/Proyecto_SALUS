using _012IP_BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_DAL
{
    public class PatenteDAL:_012IP_AbstractDAL<Patente>
    {
        public PatenteDAL() : base()
        {
        }
        public List<Patente> ListarTodo()
        {
            try
            {
                _sqlcommand.CommandText = "SELECT * FROM Permiso WHERE EsCompuesto = 0";

                _sqlserver.Open();

                var reader = _sqlcommand.ExecuteReader();
                var list = new List<Patente>();
                while (reader.Read())
                {
                    list.Add(new Patente(reader.GetString(0), reader.GetString(1)));

                }

                return list;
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


        public List<Patente> ListarPermisosDeFamilia(string id)
        {
            try
            {
                _sqlcommand.CommandText = "SELECT pm.PermisoID,pm.Nombre,pm.EsCompuesto FROM Permiso p INNER JOIN Permiso_Compuesto pc ON p.PermisoID = pc.PermisoID_Padre INNER JOIN Permiso pm ON pc.PermisoID_Hijo = pm.PermisoID WHERE p.PermisoID=@idfamilia;";
                _sqlcommand.Parameters.AddWithValue("@idfamilia", id);
                _sqlserver.Open();

                var reader = _sqlcommand.ExecuteReader();
                var list = new List<Patente>();
                while (reader.Read())
                {
                    list.Add(new Patente(reader.GetString(0), reader.GetString(1)));

                }

                return list;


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

