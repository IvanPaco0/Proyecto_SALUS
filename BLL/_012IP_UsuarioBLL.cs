using System.Net;
using System.Text.RegularExpressions;
using BE;
using DAL;
using Microsoft.VisualBasic.ApplicationServices;
using Security_and_Services;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
namespace BLL
{
    public class _012IP_UsuarioBLL
    {
        private readonly _012IP_UsuarioDAL usuarioDal;

        public _012IP_UsuarioBLL()
        {
            usuarioDal = new _012IP_UsuarioDAL();
        }
        public _012IP_LoginResult _012IP_Login(string username, string password)
        {
            try
            {
                if (SessionManager.Instance._012IP_IsLogged())
                    throw new Exception(LanguageManager.Instance.GetTraduction("YaHayUnaSesionIniciadaU"));

                var dal = usuarioDal as _012IP_UsuarioDAL;
                if (dal == null) throw new Exception(LanguageManager.Instance.GetTraduction("ErrorInternoDALInvalidaU"));

                UsuarioBE user = dal._012IP_ObtenerPorNombreUsuario(username);
                if (user != null)
                {
                    if (user.Bloqueado) return _012IP_LoginResult.Block;

                    //if (string.IsNullOrEmpty(password)) throw new Exception("Contraseña vacía");

                    if (user.Password != _012IP_Encriptador._012IP_GetHash256(password))
                    {
                        dal._012IP_SumarIntentoFallido(user.Username);

                        if (dal._012IP_ObtenerIntentosFallidos(user.DNI) >= 3)
                        {
                            dal._012IP_BloquearUsuario(user.Username);
                            return _012IP_LoginResult.Block;
                        }

                        return _012IP_LoginResult.PasswordInvalid;
                    }
                    else
                    {
                        SessionManager.Instance._012IP_Login(user);
                        dal._012IP_ReiniciarIntentos(user.Username);
                        return _012IP_LoginResult.IsValid;
                    }
                }

                return _012IP_LoginResult.IsNotFound;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return _012IP_LoginResult.Error;
            }
        }
        public void _012IP_Logout()
        {
            try
            {
                SessionManager.Instance._012IP_Logout();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void _012IP_CambiarClave(string ClaveNueva, string ClaveConfirmada)
        {
            try
            {
                if (ClaveNueva.Length < 8) throw new Exception(LanguageManager.Instance.GetTraduction("LaCableDebeTenerAlMenos8CaracteresU"));
                else if (ClaveNueva != ClaveConfirmada) throw new Exception("La clave nueva debe coincidir con la clave confirmada");
                string claveEncript = _012IP_Encriptador._012IP_GetHash256(ClaveNueva);
                if (SessionManager.Instance._012IP_GetUsuario().Password == claveEncript) throw new Exception(LanguageManager.Instance.GetTraduction("LaClaveDebeSerDiferenteALaActualU"));
                else
                {
                    (usuarioDal as _012IP_UsuarioDAL)._012IP_CambiarClave(SessionManager.Instance._012IP_GetUsuario().DNI, _012IP_Encriptador._012IP_GetHash256(ClaveNueva));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }



        }
        public void _012IP_RegistrarUsuario(UsuarioBE nUsuario)
        {
            try
            {
                _012IP_ValidarCaracteresUsuario(nUsuario);
                if (usuarioDal._012IP_BuscarAUsuarioPorDNI(nUsuario.DNI) == null)
                {
                    usuarioDal._012IP_Registrar(nUsuario);
                    throw new Exception(LanguageManager.Instance.GetTraduction("UsuarioRegistradoExitosamenteU"));
                }
                else { throw new Exception(LanguageManager.Instance.GetTraduction("UsuarioExistenteU")); }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void _012IP_ValidarCaracteresUsuario(UsuarioBE usuario)
        {

            if (!Regex.IsMatch(usuario.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) throw new Exception(LanguageManager.Instance.GetTraduction("ElFormatoDelEmailEsIncorrectoU"));
            if (!Regex.IsMatch(usuario.DNI, @"^\d{8}$")) throw new Exception(LanguageManager.Instance.GetTraduction("ElFormatoDelDNIEsIncorrectoU"));
            if (!Regex.IsMatch(usuario.Nombre, @"^.{3,}$")  || !Regex.IsMatch(usuario.Nombre, @"^.{3,}$"))
                throw new Exception(LanguageManager.Instance.GetTraduction("ElFormatoDelNomOApeEsIncorrectoU"));

        }
        public void _012IP_DesbloquearUser(UsuarioBE usuario)
        {
            try
            {
                UsuarioBE user = usuarioDal._012IP_BuscarAUsuarioPorDNI(usuario.DNI);

                if (user.Bloqueado)
                {
                    // Generar clave temporal: DNI + Nombre, hasheada
                    string nuevaClave = _012IP_Encriptador._012IP_GetHash256(user.DNI + user.Nombre);

                    usuarioDal._012IP_DesbloquearUsuario(user.DNI, nuevaClave);

                    throw new Exception(LanguageManager.Instance.GetTraduction("UsuarioFueDesbloqueadoYClaveRestauradaU"));
                }
                else
                {
                    throw new Exception(LanguageManager.Instance.GetTraduction("UsuarioNoEstaBloqueadoU"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        public List<UsuarioBE> _012IP_ListarTodosLosUsuarios() => usuarioDal._012IP_listarTodosLosUsuarios();
        public void _012IP_Modify(string dni, UsuarioBE usuarioNew)
        {
            UsuarioBE existente = usuarioDal._012IP_BuscarAUsuarioPorDNI(usuarioNew.DNI);
            if (existente != null && existente.DNI != dni)
                throw new Exception(LanguageManager.Instance.GetTraduction("YaExisteUserConEseDNIU"));
            else
            {

                UsuarioBE repetido = usuarioDal._012IP_BuscarAUsuarioPorDNI(usuarioNew.Username);
                if (repetido != null && repetido.DNI != dni)
                    throw new Exception(LanguageManager.Instance.GetTraduction("ElNombreDeUsuarioYaEstaEnUsoU"));
                else
                {
                    usuarioDal._012IP_Modificar(dni, usuarioNew);
                    throw new Exception(LanguageManager.Instance.GetTraduction("ModificacionCompletaU"));
                }

            }
        }
        public UsuarioBE _012IP_BuscarAUsuarioPorDNI(string _dni)=>usuarioDal._012IP_BuscarAUsuarioPorDNI(_dni);
        public void _012IP_EliminarLogic(string id)
        {
            try
            {
                UsuarioBE user = usuarioDal._012IP_BuscarAUsuarioPorDNI(id);

                if (user.Activo)
                {
                usuarioDal._012IP_EliminarLogico(id);
                throw new Exception(LanguageManager.Instance.GetTraduction("UsuarioFueEliminadoU"));
                   
                }
                else
                {
                    throw new Exception(LanguageManager.Instance.GetTraduction("ElUsuarioYaEstaEliminadoU"));
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public List<UsuarioBE> _012IP_ListarUsuariosActivos()
        {
            var todos = usuarioDal._012IP_listarTodosLosUsuarios();

            var activos = todos.Where(u => u.Activo).ToList() ;

            return activos as List<UsuarioBE>;
        }
    }
}
