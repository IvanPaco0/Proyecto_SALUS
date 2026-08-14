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

namespace View.SubModulos
{
    public partial class FormCambiarClave : Form, IObserver
    {
        public FormCambiarClave()
        {
            InitializeComponent();
            UsuarioBLL = new _012IP_UsuarioBLL();
            IniciarControles();
        }
        public FormCambiarClave(Form FormMenu)
        {
            InitializeComponent();
            UsuarioBLL = new _012IP_UsuarioBLL();
            _menu = FormMenu;
            IniciarControles();
        }
        private Form _menu;
        _012IP_UsuarioBLL UsuarioBLL;
        private void btnAceptar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ValidarCamposVacios(txtClaveActual, txtClaveNueva, txtClaveConfirmada))
                {
                    if (SessionManager.Instance._012IP_GetUsuario().Password == _012IP_Encriptador._012IP_GetHash256(txtClaveActual.Text))
                    {
                        UsuarioBLL._012IP_CambiarClave(txtClaveNueva.Text, txtClaveConfirmada.Text);
                        MessageBox.Show(LanguageManager.Instance.GetTraduction("ContraseñaCambiadaCC"));
                        txtClaveActual.Text = string.Empty;
                        txtClaveActual.Text = string.Empty;
                        txtClaveConfirmada.Text = string.Empty;
                        UsuarioBLL._012IP_Logout();
                        _menu.Hide();
                        this.Close();
                        FormLogin principal = new FormLogin();
                        principal.ShowDialog();

                    }
                    else
                    {
                        throw new Exception(LanguageManager.Instance.GetTraduction("ContraseñaIncorrectaCC"));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private bool ValidarCamposVacios(params Control[] controles)
        {
            
            StringBuilder mensaje = new StringBuilder();
            bool hayVacios = false;
            Control primerInvalido = null;

            foreach (Control c in controles)
            {
                string nombreCampo = c.Tag?.ToString() ?? c.Name;

                if (c is TextBox txt && string.IsNullOrWhiteSpace(txt.Text))
                {
                    mensaje.AppendLine(LanguageManager.Instance.GetTraduction("ElCampoCC") +" "+ LanguageManager.Instance.GetTraduction(nombreCampo) + " " + LanguageManager.Instance.GetTraduction("EstaVacioCC"));
                    if (primerInvalido == null) primerInvalido = txt;
                    hayVacios = true;
                }
            }

            if (hayVacios)
            {
                MessageBox.Show(mensaje.ToString(), LanguageManager.Instance.GetTraduction("FaltanCompletarCamposCC"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                primerInvalido?.Focus();
            }

            return !hayVacios;
        }

        private void pbMostrarClave_Click(object sender, EventArgs e)
        {
            pbOcultarClave.Visible = true;
            pbMostrarClave.Visible = false;
            txtClaveActual.UseSystemPasswordChar = false;
        }
        private void IniciarControles()
        {
            txtClaveActual.UseSystemPasswordChar = true;
            txtClaveNueva.UseSystemPasswordChar = true;
            txtClaveConfirmada.UseSystemPasswordChar = true;
            pbMostrarClave.Visible = true;
            pbOcultarClave.Visible = false;
        }

        private void pbOcultarClave_Click(object sender, EventArgs e)
        {
            pbOcultarClave.Visible = false;
            pbMostrarClave.Visible = true;
            txtClaveActual.UseSystemPasswordChar = true;
        }
        //
        private void pbMostrarClaveNueva_Click(object sender, EventArgs e)
        {
            pbMostrarClaveNueva.Visible = false;
            pbOcultarClaveNueva.Visible = true;
            txtClaveNueva.UseSystemPasswordChar = false;
        }
        //
        private void pbOcultarClaveNueva_Click(object sender, EventArgs e)
        {
            pbOcultarClaveNueva.Visible = false;
            pbMostrarClaveNueva.Visible = true;
            txtClaveNueva.UseSystemPasswordChar = true;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pbMostrarConfirmarClave.Visible = false;
            pcOcultarConfirmarClave.Visible = true;
            txtClaveConfirmada.UseSystemPasswordChar = false;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            pcOcultarConfirmarClave.Visible = false;
            pbMostrarConfirmarClave.Visible = true;
            txtClaveConfirmada.UseSystemPasswordChar = true;
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            lblClaveActual.Text = lenguaje.GetTraduction("lblClaveActual");
            lblClaveNueva.Text = lenguaje.GetTraduction("lblClaveNueva");
            lblConfirmarClave.Text = lenguaje.GetTraduction("lblConfirmarClave");
            btnAceptar.Text = lenguaje.GetTraduction("btnAceptar");
        }

        private void FormCambiarClave_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            LanguageManager.Instance.CargarIdiomaPredeterminado();
        }
    }

}
