using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;
using BLL;
using Security_and_Services;
using View.SubModulos;
using static System.Collections.Specialized.BitVector32;

namespace View
{
    public partial class FormLogin : Form,IObserver
    {
        public FormLogin()
        {
            InitializeComponent();
            IniciarControles();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (_012IP_ValidarCamposVacios(txtbUsuario, txtbContraseña)) ;
                {
                    _012IP_UsuarioBLL usuarioBLL = new _012IP_UsuarioBLL();
                    switch (usuarioBLL._012IP_Login(txtbUsuario.Text, txtbContraseña.Text))
                    {
                        case _012IP_LoginResult.PasswordInvalid:
                            lblMensageError.Visible = true;
                            lblMensageError.Text = LanguageManager.Instance.GetTraduction("ContrasenaIncorrectaVuelvaIntentarloL");
                            break;
                        case _012IP_LoginResult.IsNotFound:
                            lblMensageError.Visible = true;
                            lblMensageError.Text = LanguageManager.Instance.GetTraduction("ElUsuarioEsIncorrectoL");
                            break;
                        case _012IP_LoginResult.IsValid:
                            if (SessionManager.Instance._012IP_GetUsuario().Password == _012IP_Encriptador._012IP_GetHash256((SessionManager.Instance._012IP_GetUsuario().DNI + SessionManager.Instance._012IP_GetUsuario().Nombre)))
                            {
                                this.Hide();
                                FormCambiarClave principal = new FormCambiarClave();
                                principal.ShowDialog();
                            }
                            else
                            {
                                this.Hide();
                                FormHome principal = new FormHome();
                                principal.ShowDialog();

                            }
                            break;
                        case _012IP_LoginResult.Block:
                            MessageBox.Show(LanguageManager.Instance.GetTraduction("ElUsuarioHaSidoBloqueadoL"));
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private bool _012IP_ValidarCamposVacios(params Control[] controles)
        {
            StringBuilder mensaje = new StringBuilder();
            bool hayVacios = false;
            Control primerInvalido = null;

            foreach (Control c in controles)
            {
                string nombreCampo = c.Tag?.ToString() ?? c.Name;

                if (c is TextBox txt && string.IsNullOrWhiteSpace(txt.Text))
                {
                    mensaje.AppendLine($"{LanguageManager.Instance.GetTraduction("ElCampoL")} \"{LanguageManager.Instance.GetTraduction(nombreCampo)}\" {LanguageManager.Instance.GetTraduction("EstaVacioL")}");
                    if (primerInvalido == null) primerInvalido = txt;
                    hayVacios = true;
                }
            }

            if (hayVacios)
            {
                MessageBox.Show(mensaje.ToString(), LanguageManager.Instance.GetTraduction("FaltanCompletarCamposL"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                primerInvalido?.Focus(); // Enfocar el primer campo con error
            }

            return !hayVacios; // true si está todo bien
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pbMostrarClave.Visible = false;
            pbOcultarClave.Visible = true;
            txtbContraseña.UseSystemPasswordChar = false;
        }

        private void pbOcultarClave_Click(object sender, EventArgs e)
        {
            pbOcultarClave.Visible = false;
            pbMostrarClave.Visible = true;
            txtbContraseña.UseSystemPasswordChar = true;
        }
        private void IniciarControles()
        {
            txtbContraseña.UseSystemPasswordChar = true;
            pbMostrarClave.Visible = true;
            pbOcultarClave.Visible = false;
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            LanguageManager.Instance.CargarIdiomaPredeterminado();
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            lblInicioDeSesion.Text= lenguaje.GetTraduction("lblInicioDeSesion");
            lblUsuario.Text = lenguaje.GetTraduction("lblUsuario");
            lblContrasena.Text = lenguaje.GetTraduction("lblContrasena");
            lblMensageError.Text= lenguaje.GetTraduction("lblMensageError");
            btnAcceder.Text = lenguaje.GetTraduction("btnAcceder");
            btnSalir.Text = lenguaje.GetTraduction("btnSalir");
        }
    }
}
