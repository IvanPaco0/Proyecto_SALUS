using _012IP_BE;
using _012IP_DAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BLL
{
    public class PatenteBLL
    {
        private readonly PatenteDAL patenteDal;


        public PatenteBLL()
        {
            patenteDal = new PatenteDAL();
        }


        public object ListarTodo()
        {
            try
            {
                return patenteDal.ListarTodo();

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public List<Patente> ListarPermisosDeFamilia(string idfamilia)
        {
            try
            {
                return (patenteDal as PatenteDAL).ListarPermisosDeFamilia(idfamilia);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
