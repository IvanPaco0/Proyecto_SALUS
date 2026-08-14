using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using View.SubModulos;
using System.IO;
using BE;
using BLL;
using Security_and_Services;
using System.Text.RegularExpressions;


namespace View.SubModulos
{
    public partial class FormGestionarUsuario : Form,IObserver
    {
        public FormGestionarUsuario()
        {
            InitializeComponent();
            _012IP_ReiniciarBotones();
            usuarioBLL = new _012IP_UsuarioBLL();
            _012IP_MostrarUsuarios(dataGridView1, usuarioBLL._012IP_ListarUsuariosActivos());
            _012IP_ConfigurarGrillaSeleccionFila(dataGridView1);


        }
        private _012IP_UserAction userAction;
        private _012IP_UsuarioBLL usuarioBLL;
        private void btnCrear_Click(object sender, EventArgs e)
        {
            userAction = _012IP_UserAction.Add;
            lblModo.Text = LanguageManager.Instance.GetTraduction("ModoAnadirGU");
            _012IP_EnabledControls(btnCrear, btnModificar, btnActDes, btnDesbloquear, btnCancelar, btnAplicar, dataGridView1, rdbtnActivos, rdbtnTodos, txtNombre, txtApellido, txtDNI, txtGmail, cbRol);
            AbrirPanelEntradaDatos();
        }
        private void _012IP_EnabledControls(params Control[] controls)
        {
            foreach (Control b in controls)
            {
                b.Enabled = !b.Enabled;
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                switch (userAction)
                {
                    case _012IP_UserAction.Add:
                        if (_012IP_ValidarCamposVacios(txtNombre, txtApellido, txtDNI, txtGmail, cbRol) && _012IP_ValidarEntradaUsuario())
                        {
                            usuarioBLL._012IP_RegistrarUsuario(new UsuarioBE(txtDNI.Text, txtNombre.Text, txtApellido.Text, txtNombre.Text + txtApellido.Text, _012IP_Encriptador._012IP_GetHash256(txtDNI.Text + txtNombre.Text), txtGmail.Text, false, true, cbRol.Text));
                            _012IP_ReiniciarBotones();
                            _012IP_MostrarUsuarios(dataGridView1, usuarioBLL._012IP_ListarUsuariosActivos());
                        }
                        break;
                    case _012IP_UserAction.Delete:
                        usuarioBLL._012IP_EliminarLogic((dataGridView1.SelectedRows[0].DataBoundItem as UsuarioBE).DNI);
                        _012IP_ReiniciarBotones();
                        _012IP_MostrarUsuarios(dataGridView1, usuarioBLL._012IP_ListarUsuariosActivos());
                        break;
                    case _012IP_UserAction.Modify:
                        if (_012IP_ValidarCamposVacios(txtNombre, txtApellido, txtDNI, txtUsuario, txtGmail, cbRol) && _012IP_ValidarEntradaUsuario())
                        {
                            usuarioBLL._012IP_Modify((dataGridView1.SelectedRows[0].DataBoundItem as UsuarioBE).DNI, new UsuarioBE(txtDNI.Text, txtNombre.Text, txtApellido.Text, txtUsuario.Text, string.Empty, txtGmail.Text, default, default, cbRol.Text));
                            _012IP_MostrarUsuarios(dataGridView1, usuarioBLL._012IP_ListarUsuariosActivos());
                            _012IP_ReiniciarBotones();
                        }
                        break;
                    case _012IP_UserAction.UnBlock:
                        usuarioBLL._012IP_DesbloquearUser(dataGridView1.SelectedRows[0].DataBoundItem as UsuarioBE);
                        _012IP_ReiniciarBotones();
                        _012IP_MostrarUsuarios(dataGridView1, usuarioBLL._012IP_ListarUsuariosActivos());
                        break;
                    case _012IP_UserAction.Consult:
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                _012IP_ReiniciarBotones();
                _012IP_MostrarUsuarios(dataGridView1, usuarioBLL._012IP_ListarUsuariosActivos());
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDesbloquear_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                userAction = _012IP_UserAction.UnBlock;
                lblModo.Text = LanguageManager.Instance.GetTraduction("ModoDesbloquearGU");
                _012IP_EnabledControls(btnCrear, btnModificar, btnActDes, rdbtnActivos, rdbtnTodos, btnAplicar, btnCancelar, btnDesbloquear);
            }
            else
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("SeleccioneUnUsuarioGU"));
            }

        }
        public void _012IP_MostrarUsuarios(DataGridView dgv, object obj)
        {
            dgv.DataSource = null;
            dgv.DataSource = obj;
            if (obj is List<UsuarioBE> lista)
            {
                for (int i = 0; i < lista.Count && i < dgv.Rows.Count; i++)
                {
                    if (lista[i].Bloqueado)
                    {
                        dgv.Rows[i].DefaultCellStyle.ForeColor = Color.Red;
                    }
                    else
                    {
                        dgv.Rows[i].DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
                lblNumeroUsuarios.Text = Convert.ToString(lista.Count);
            }
        }



        private void btnModificar_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count > 0)
            {
                userAction = _012IP_UserAction.Modify;
                lblModo.Text = LanguageManager.Instance.GetTraduction("ModoModificarGU");
                _012IP_EnabledControls(btnCrear, btnModificar, btnDesbloquear, btnActDes, rdbtnActivos, rdbtnTodos, btnAplicar, btnCancelar, rdbtnActivos, rdbtnTodos, txtNombre, txtApellido, txtDNI, txtGmail, txtUsuario, cbRol);
                dataGridView1_SelectionChanged(null, null);
                AbrirPanelEntradaDatos();
            }
            else
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("SeleccioneUnUsuarioGU"));
            }

        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (userAction == _012IP_UserAction.Delete || userAction == _012IP_UserAction.Modify || userAction == _012IP_UserAction.UnBlock)
            {
                UsuarioBE user = usuarioBLL._012IP_BuscarAUsuarioPorDNI(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
                txtDNI.Text = user.DNI;
                txtNombre.Text = user.Nombre;
                txtApellido.Text = user.Apellido;
                txtUsuario.Text = user.Username;
                txtGmail.Text = user.Email;
                cbRol.Text = user.Rol;
            }
        }

        private void btnActDes_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                userAction = _012IP_UserAction.Delete;
                lblModo.Text = LanguageManager.Instance.GetTraduction("ModoEliminarGU"); 
                _012IP_EnabledControls(btnCrear, btnModificar, btnActDes, btnDesbloquear, rdbtnActivos, rdbtnTodos, btnAplicar, btnCancelar);
            }
            else
            {
                MessageBox.Show(LanguageManager.Instance.GetTraduction("SeleccioneUnUsuarioGU"));
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            _012IP_ReiniciarBotones();

        }
        private void _012IP_ReiniciarBotones()
        {

            txtNombre.Clear();
            txtApellido.Clear();
            txtDNI.Clear();
            txtGmail.Clear();
            txtUsuario.Clear();
            cbRol.SelectedIndex = -1;


            btnCancelar.Enabled = false;
            btnAplicar.Enabled = false;


            btnCrear.Enabled = true;
            btnModificar.Enabled = true;
            btnActDes.Enabled = true;
            btnDesbloquear.Enabled = true;
            btnAplicar.Enabled = false;
            btnCancelar.Enabled = false;


            txtNombre.Enabled = false;
            txtApellido.Enabled = false;
            txtDNI.Enabled = false;
            txtGmail.Enabled = false;
            txtUsuario.Enabled = false;
            cbRol.Enabled = false;
            rdbtnActivos.Enabled = true;
            rdbtnTodos.Enabled = true;
            dataGridView1.Enabled = true;
            lblModo.Text = LanguageManager.Instance.GetTraduction("ModoConsultaGU");
            userAction = _012IP_UserAction.Consult;

            pnEntradaDatos.Width = 0;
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
                    mensaje.AppendLine(LanguageManager.Instance.GetTraduction("ElCampoGU") + " " + LanguageManager.Instance.GetTraduction(nombreCampo) + " " + LanguageManager.Instance.GetTraduction("EstaVacioGU"));
                    if (primerInvalido == null) primerInvalido = txt;
                    hayVacios = true;
                }
                else if (c is ComboBox cb && cb.SelectedIndex == -1)
                {
                    mensaje.AppendLine(LanguageManager.Instance.GetTraduction("ElCampoGU") + " " + LanguageManager.Instance.GetTraduction(nombreCampo) + " " + LanguageManager.Instance.GetTraduction("NoFueSeleccionadoGU"));
                    if (primerInvalido == null) primerInvalido = cb;
                    hayVacios = true;
                }
            }

            if (hayVacios)
            {
                MessageBox.Show(mensaje.ToString(), LanguageManager.Instance.GetTraduction("FaltanCompletarCampoGU"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                primerInvalido?.Focus(); // Enfocar el primer campo con error
            }

            return !hayVacios; // true si está todo bien
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rdbtnTodos_CheckedChanged(object sender, EventArgs e)
        {
            _012IP_MostrarUsuarios(dataGridView1, usuarioBLL._012IP_ListarTodosLosUsuarios() as List<UsuarioBE>);
        }

        private void rdbtnActivos_CheckedChanged(object sender, EventArgs e)
        {
            _012IP_MostrarUsuarios(dataGridView1, usuarioBLL._012IP_ListarUsuariosActivos() as List<UsuarioBE>);
        }
        private void _012IP_ConfigurarGrillaSeleccionFila(DataGridView dgv)
        {
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
        }
        private bool _012IP_ValidarEntradaUsuario()
        {
            StringBuilder errores = new StringBuilder();

            // Validar Nombre y Apellido (solo letras y espacios)
            if (!Regex.IsMatch(txtNombre.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s]+$"))
                errores.AppendLine(LanguageManager.Instance.GetTraduction("ElCampoNombreGU"));

            if (!Regex.IsMatch(txtApellido.Text.Trim(), @"^[a-zA-ZáéíóúÁÉÍÓÚüÜñÑ\s]+$"))
                errores.AppendLine(LanguageManager.Instance.GetTraduction("ElCampoApellidoGU"));

            // Validar DNI: 8 dígitos
            if (!Regex.IsMatch(txtDNI.Text.Trim(), @"^\d{8}$"))
                errores.AppendLine(LanguageManager.Instance.GetTraduction("ElCampoDNIGU"));

            if (!(userAction == _012IP_UserAction.Add))
            {
                // Validar Username (mínimo 6 caracteres)
                if (string.IsNullOrWhiteSpace(txtUsuario.Text) || txtUsuario.Text.Length < 4)
                    errores.AppendLine(LanguageManager.Instance.GetTraduction("ElNombreUsuarioGU"));
            }
            // Validar Email con regex simple
            if (!Regex.IsMatch(txtGmail.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                errores.AppendLine(LanguageManager.Instance.GetTraduction("ElCorreoElectronicoGU"));

            // Validar Rol seleccionado
            if (string.IsNullOrWhiteSpace(cbRol.Text))
                errores.AppendLine(LanguageManager.Instance.GetTraduction("DebeSeleccionarGU"));

            // Mostrar errores si hay
            if (errores.Length > 0)
            {
                MessageBox.Show(errores.ToString(), LanguageManager.Instance.GetTraduction("ErrorEntradaDatos"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }
        private void AbrirPanelEntradaDatos()
        {
            try
            {
                if (pnEntradaDatos.Width == 200) { pnEntradaDatos.Width = 0; }
                else { pnEntradaDatos.Width = 200; }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FormGestionarUsuario_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            LanguageManager.Instance.CargarIdiomaPredeterminado();
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            lblSubtitulo2.Text = lenguaje.GetTraduction("lblSubtitulo2");
            lblSubtitulo1.Text = lenguaje.GetTraduction("lblSubtitulo1");
            lblModo.Text = lenguaje.GetTraduction("lblModo");
            rdbtnActivos.Text = lenguaje.GetTraduction("rdbtnActivos");
            rdbtnTodos.Text = lenguaje.GetTraduction("rdbtnTodos");
            btnCrear.Text = lenguaje.GetTraduction("btnCrear");
            btnDesbloquear.Text = lenguaje.GetTraduction("btnDesbloquear");
            btnModificar.Text = lenguaje.GetTraduction("btnModificar");
            btnActDes.Text = lenguaje.GetTraduction("btnActDes");
            btnAplicar.Text = lenguaje.GetTraduction("btnAplicarGU");
            btnCancelar.Text = lenguaje.GetTraduction("btnCancelarGU");
            lblNombre.Text = lenguaje.GetTraduction("lblNombre");
            lblApellido.Text = lenguaje.GetTraduction("lblApellido");
            lblDNI.Text = lenguaje.GetTraduction("lblDNI");
            lblGmail.Text = lenguaje.GetTraduction("lblGmail");
            lblNombreUsuario.Text = lenguaje.GetTraduction("lblNombreUsuario");
            lblRol.Text = lenguaje.GetTraduction("lblRol");
        }
    }
}
