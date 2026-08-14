using _012IP_BLL;
using BE;
using BLL;
using Security_and_Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _012IP_View.SubModulos
{
    public partial class FormAltaMedico : Form, IObserver
    {
        public FormAltaMedico()
        {
            InitializeComponent();
            usuarioBLL = new _012IP_UsuarioBLL();
            medicoBLL = new MedicoBLL();
            _012IP_MostrarUsuarios(dgvDoctor, usuarioBLL._012IP_ListarTodosLosUsuarios().Where(x => x.Rol == "3" || x.Rol == "Medico").ToList());
            userAction = new _012IP_UserAction();
            

        }
        _012IP_UserAction userAction;
        _012IP_UsuarioBLL usuarioBLL;
        MedicoBLL medicoBLL;

        public void _012IP_MostrarUsuarios(DataGridView dgv, object obj)
        {
            dgv.DataSource = null;
            dgv.DataSource = obj;
            if (obj is List<UsuarioBE> lista)
            {
                for (int i = 0; i < lista.Count && i < dgv.Rows.Count; i++)
                {
                    if (medicoBLL.ExisteMedicoAlta(lista[i].DNI))
                    {
                        dgv.Rows[i].DefaultCellStyle.ForeColor = Color.Red;
                    }
                    else
                    {
                        dgv.Rows[i].DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
            }
        }

        private void _012IP_ConfigurarGrillaSeleccionFila(DataGridView dgv)
        {
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            try
            {
                userAction = _012IP_UserAction.Add;
                _012IP_EnabledControls(btnAlta, btnBaja, btnCancelar, btnAplicar, cbEspecialidad, cbTurno);
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            switch (userAction)
            {
                case _012IP_UserAction.Add:
                    if (dgvDoctor.SelectedRows.Count > 0 && _012IP_ValidarCamposVacios(cbEspecialidad, cbTurno))
                    {///////////////////////////////////tira error de referencia nula
                        string dni = (dgvDoctor.SelectedRows[0].DataBoundItem as UsuarioBE).DNI.ToString();
                        if (medicoBLL.ExisteMedicoAlta(dni))
                        {
                            MessageBox.Show(LanguageManager.Instance.GetTraduction("MsjMedicoYaEstaAlta"));
                            _012IP_EnabledControls(btnAlta, btnBaja, btnCancelar, btnAplicar, cbEspecialidad, cbTurno);
                            _012IP_MostrarUsuarios(dgvDoctor, usuarioBLL._012IP_ListarTodosLosUsuarios().Where(x => x.Rol == "3" || x.Rol == "Medico").ToList());
                        }
                        else
                        {
                            medicoBLL._012IP_AltaMedico((dgvDoctor.SelectedRows[0].DataBoundItem as UsuarioBE).DNI, cbEspecialidad.Text, cbTurno.Text);
                            _012IP_EnabledControls(btnAlta, btnBaja, btnCancelar, btnAplicar, cbEspecialidad, cbTurno);
                            _012IP_MostrarUsuarios(dgvDoctor, usuarioBLL._012IP_ListarTodosLosUsuarios().Where(x => x.Rol == "3" || x.Rol == "Medico").ToList());
                        }
                    }
                    break;
                case _012IP_UserAction.Delete:
                    medicoBLL._012IP_BajaMedico((dgvDoctor.SelectedRows[0].DataBoundItem as UsuarioBE).DNI);
                    _012IP_MostrarUsuarios(dgvDoctor, usuarioBLL._012IP_ListarTodosLosUsuarios().Where(x => x.Rol == "3" || x.Rol == "Medico").ToList());
                    _012IP_EnabledControls(btnAlta, btnBaja, btnCancelar, btnAplicar);
                    break;

                default:
                    break;
            }

        }

        private void _012IP_EnabledControls(params Control[] controls)
        {
            foreach (Control b in controls)
            {
                b.Enabled = !b.Enabled;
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
                    mensaje.AppendLine(LanguageManager.Instance.GetTraduction("ElCampoAM") + " " + LanguageManager.Instance.GetTraduction(nombreCampo) + " " + LanguageManager.Instance.GetTraduction("EstaVacioAM"));
                    if (primerInvalido == null) primerInvalido = txt;
                    hayVacios = true;
                }
                else if (c is ComboBox cb && cb.SelectedIndex == -1)
                {
                    mensaje.AppendLine(LanguageManager.Instance.GetTraduction("ElCampoAM") + " " + LanguageManager.Instance.GetTraduction(nombreCampo) + " " + LanguageManager.Instance.GetTraduction("NoFueSeleccionadoAM"));
                    if (primerInvalido == null) primerInvalido = cb;
                    hayVacios = true;
                }
            }

            if (hayVacios)
            {
                MessageBox.Show(mensaje.ToString(), LanguageManager.Instance.GetTraduction("FaltanCompletarCamposAM"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                primerInvalido?.Focus(); // Enfocar el primer campo con error
            }

            return !hayVacios; // true si está todo bien
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            cbEspecialidad.Enabled = false;
            cbTurno.Enabled = false;
            btnAplicar.Enabled = false;
            btnCancelar.Enabled = false;
            btnAlta.Enabled = true;
            btnBaja.Enabled = true;
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            userAction = _012IP_UserAction.Delete;
            _012IP_EnabledControls(btnAlta, btnBaja, btnCancelar, btnAplicar);
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            lblEspecialidad.Text = lenguaje.GetTraduction("lblEspecialidad");
            lblTurno.Text = lenguaje.GetTraduction("lblTurno");
            btnAlta.Text = lenguaje.GetTraduction("btnAlta");
            btnBaja.Text = lenguaje.GetTraduction("btnBaja");
            btnAplicar.Text = lenguaje.GetTraduction("btnAplicar");
            btnCancelar.Text = lenguaje.GetTraduction("btnCancelar");
        }

        private void FormAltaMedico_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            LanguageManager.Instance.CargarIdiomaPredeterminado();
            _012IP_MostrarUsuarios(dgvDoctor, usuarioBLL._012IP_ListarTodosLosUsuarios().Where(x => x.Rol == "3" || x.Rol == "Medico").ToList());
        }
    }
}
