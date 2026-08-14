using BE;
namespace Security_and_Services
{
    public class SessionManager
    {
        private static SessionManager _manager;
        private static object _lock = new object();
        private UsuarioBE _usuario;

        public UsuarioBE _012IP_GetUsuario() => _usuario;
        public static SessionManager Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_manager == null) _manager = new SessionManager();
                    return _manager;
                }
            }
        }
        public void _012IP_Login(UsuarioBE usuario)
        {
            _manager._usuario = usuario;
        }
        public bool _012IP_IsLogged()
        {
            return _manager._usuario != null;
        }
        public void _012IP_Logout()
        {
            if (_manager != null) _manager._usuario = null;

        }
    }
}
