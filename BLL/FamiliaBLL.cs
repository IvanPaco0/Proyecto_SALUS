using _012IP_BE;
using _012IP_DAL;
using Security_and_Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _012IP_BLL
{
    public class FamiliaBLL
    {
        private readonly FamiliaDAL familiaDal;

        public FamiliaBLL()
        {
            familiaDal = new FamiliaDAL();
        }

        public void Eliminar(string id)
        {
            try
            {
                (familiaDal as FamiliaDAL).Eliminar(id);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void EliminarFamDeFam(string id)
        {
            try
            {
                (familiaDal as FamiliaDAL).EliminarFamiliaDeFamilia(id);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public object ListarTodo()
        {
            try
            {
                return familiaDal.ListarTodo();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void EliminarPermisoDeFamilia(string idfamilia, string idpermiso)
        {
            try
            {
                (familiaDal as FamiliaDAL).EliminarPermisoDeFamilia(idfamilia, idpermiso);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void Registrar(Familia entity)
        {
            try
            {
                familiaDal.Registrar(entity);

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
                (familiaDal as FamiliaDAL).AgregarPermisoEnFamilia(idfamilia, idpermiso);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void AgregarPermisoEnFamilia(string idfamilia, List<IPermisoCompuesto> permisos)
        {
            try
            {
                foreach (IPermisoCompuesto item in permisos)
                {
                    (familiaDal as FamiliaDAL).AgregarPermisoEnFamilia(idfamilia, item.Codigo);

                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public int CantidadDeFamilias()
        {
            try
            {
                return (familiaDal as FamiliaDAL).CantidadDeFamilias();

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public int CantidadPerfilesAsociados(string idfamilia)
        {
            try
            {

                return (familiaDal as FamiliaDAL).CantidadPerfilesAsociados(idfamilia);

            }
            catch (Exception ex)
            {

                throw ex;
            }

        }
    }
}
