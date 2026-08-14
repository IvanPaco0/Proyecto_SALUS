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
    public class PerfilBLL
    {
        private readonly PerfilDAL perfilDal;

        public PerfilBLL()
        {
            perfilDal = new PerfilDAL();
        }
        public void Eliminar(string id)
        {

            try
            {
                perfilDal.Eliminar(id);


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

                return (perfilDal as PerfilDAL).ListarTodo();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public PerfilBE ObtenerPorID(string id)
        {
            try
            {
                PerfilBE perfil = perfilDal.ObtenerPorID(id);

                return perfil != null ? perfil : throw new Exception("No se encontro el perfil");

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public List<IPermisoCompuesto> ObtenerPermisosPerfil(string id)
        {
            try
            {

                return (perfilDal as PerfilDAL).ObtenerPermisosPerfil(id);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void Registrar(PerfilBE entity)
        {
            try
            {
                perfilDal.Registrar(entity);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void AgregarPermisosEnPerfil(string idperfil, List<IPermisoCompuesto> permisos_compuestos)
        {

            try
            {

                (perfilDal as PerfilDAL).AgregarPermisosEnPerfil(idperfil, permisos_compuestos);


            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public PerfilBE ObtenerPerfilPorNombre(string nombre)
        {
            try
            {
                PerfilBE perfil = (perfilDal as PerfilDAL).ObtenerPerfilPorNombre(nombre);

                return perfil != null ? perfil : throw new Exception("No se encontro un perfil asignado en este usuario. Por favor, comunicarse con el administrador");
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void AsignarPerfilUsuario(string id_perfil, string dni)
        {
            try
            {
                (perfilDal as PerfilDAL).AsignarPerfilUsuario(id_perfil, dni);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void QuitarPermiso(string id_perfil, string codigo_permiso)
        {
            try
            {
                (perfilDal as PerfilDAL).QuitarPermisoPerfil(id_perfil, codigo_permiso);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public int ContarUsuariosAsociados(string idperfil)
        {
            try
            {
                return (perfilDal as PerfilDAL).CantidadUsuariosAsociados(idperfil);

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
    }
}
