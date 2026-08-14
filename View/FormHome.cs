
using System.Windows.Forms;
using _012IP_View.SubModulos;
using BLL;
using Security_and_Services;
using View.SubModulos;

namespace View
{
    public partial class FormHome : Form, IObserver
    {
        public FormHome()
        {
            InitializeComponent();
            InicioPanelesSub();
            _012IP_CambiarForm(new FormInicio());
            lblActualUsuario.Text = SessionManager.Instance._012IP_GetUsuario().Username;
        }
        private void _012IP_CambiarForm(Form subform)
        {

            foreach (Control item in panelContenedor.Controls)
            {
                if (item is Form form)
                {
                    if (form.GetType() == subform.GetType())
                    {
                        return;
                    }
                    form.Close();
                    panelContenedor.Controls.Remove(form);
                    form.Dispose();
                    break;
                }
            }
            subform.TopLevel = false;
            subform.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(subform);
            subform.BringToFront();
            subform.Show();
        }


        private void btnBarraMenu_Click(object sender, EventArgs e)
        {
            try
            {
                if (panelLateral.Width == 265) { panelLateral.Width = 0; }
                else { panelLateral.Width = 265; }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btLogout_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(LanguageManager.Instance.GetTraduction("MsjCerrarSesion"), "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var usuarioBll = new _012IP_UsuarioBLL();
                    usuarioBll._012IP_Logout();
                    LanguageManager.Instance.EliminarObservador(this);
                    this.Hide();
                    FormLogin login = new FormLogin();
                    login.ShowDialog();

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btCambiarClave_Click(object sender, EventArgs e)
        {
            try
            {

                _012IP_CambiarForm(new FormCambiarClave(this));
                lblTitulo.Text = LanguageManager.Instance.GetTraduction("LblTituloCambiarClaveH");

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void btLogin_Click(object sender, EventArgs e)
        {
            try
            {

                _012IP_CambiarForm(new FormLogin());



            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btGestionUsuario_Click_1(object sender, EventArgs e)
        {
            try
            {
                _012IP_CambiarForm(new FormGestionarUsuario());
                lblTitulo.Text = LanguageManager.Instance.GetTraduction("LblTituloGestionUsuarioH");
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void DesplegarSubMenu(Panel panel, int inicio, int final)
        {
            try
            {
                if (panel.Height == final) { panel.Height = inicio; }
                else { panel.Height = final; }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void InicioPanelesSub()
        {
            panelSubAdministrador.Height = 0;
            panelSubMaestro.Height = 0;
            panelSubUsuario.Height = 0;
            panelSubTurnero.Height = 0;
            panelSubGestionDeConsulta.Height = 0;
            panelSubReporte.Height = 0;
        }

        private void btnAdministrador_Click(object sender, EventArgs e)
        {
            DesplegarSubMenu(panelSubAdministrador, 0, 85);
        }

        private void btnMaestro_Click_1(object sender, EventArgs e)
        {
            DesplegarSubMenu(panelSubMaestro, 0, 85);
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            DesplegarSubMenu(panelSubUsuario, 0, 165);
        }

        private void btnTurnero_Click(object sender, EventArgs e)
        {
            DesplegarSubMenu(panelSubTurnero, 0, 45);
        }

        private void btnGestionDeConsulta_Click(object sender, EventArgs e)
        {
            DesplegarSubMenu(panelSubGestionDeConsulta, 0, 45);
        }

        private void btnReporte_Click(object sender, EventArgs e)
        {
            DesplegarSubMenu(panelSubReporte, 0, 45);
        }

        private void pbSimboloSistema_Click(object sender, EventArgs e)
        {
            try
            {
                _012IP_CambiarForm(new FormInicio());
                lblTitulo.Text = LanguageManager.Instance.GetTraduction("LblTitulo");
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        private void btnRegistrarPaciente_Click(object sender, EventArgs e)
        {
            try
            {
                _012IP_CambiarForm(new FormRegistrarPacientes());
                lblTitulo.Text = LanguageManager.Instance.GetTraduction("LblTituloRegistrarPacienteH");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void brnAltaMedico_Click(object sender, EventArgs e)
        {
            _012IP_CambiarForm(new FormAltaMedico());
            lblTitulo.Text = LanguageManager.Instance.GetTraduction("lblTituloAltaMedicoH");
        }

        private void btnReservarTurno_Click(object sender, EventArgs e)
        {
            _012IP_CambiarForm(new FormReservarTurno());
            lblTitulo.Text = LanguageManager.Instance.GetTraduction("lblTituloReservaTurnoH");
        }

        private void btnPerfiles_Click(object sender, EventArgs e)
        {
            _012IP_CambiarForm(new FormGestionPerfiles());
            lblTitulo.Text = LanguageManager.Instance.GetTraduction("LblTituloPerfilesH");
        }
        

        private void btnCambiarIdioma_Click(object sender, EventArgs e)
        {
            _012IP_CambiarForm(new FormCambiarIdioma());
            lblTitulo.Text = LanguageManager.Instance.GetTraduction("LblTituloCambiarIdiomaH");
        }

        private void FormHome_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            LanguageManager.Instance.NotificarObservadores();
            
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            btnAdministrador.Text = lenguaje.GetTraduction("btnAdministrador");
            btGestionUsuario.Text = lenguaje.GetTraduction("btGestionUsuario");
            btnPerfiles.Text = lenguaje.GetTraduction("btnPerfiles");
            btnMaestro.Text = lenguaje.GetTraduction("btnMaestro");
            btnRegistrarPaciente.Text = lenguaje.GetTraduction("btnRegistrarPaciente");
            brnAltaMedico.Text = lenguaje.GetTraduction("brnAltaMedico");
            btnUsuario.Text = lenguaje.GetTraduction("btnUsuario");
            btLogin.Text = lenguaje.GetTraduction("btLogin");
            btLogout.Text = lenguaje.GetTraduction("btLogout");
            btCambiarClave.Text = lenguaje.GetTraduction("btCambiarClave");
            btnCambiarIdioma.Text = lenguaje.GetTraduction("btnCambiarIdioma");
            btnTurnero.Text = lenguaje.GetTraduction("btnTurnero");
            btnReservarTurno.Text = lenguaje.GetTraduction("btnReservarTurno");
            btnGestionDeConsulta.Text = lenguaje.GetTraduction("btnGestionDeConsulta");
            btnReporte.Text = lenguaje.GetTraduction("btnReporte");
            lblTitulo.Text = lenguaje.GetTraduction("lblTitulo");
            lblConectado.Text = lenguaje.GetTraduction("lblConectado");
        }

    }
}
