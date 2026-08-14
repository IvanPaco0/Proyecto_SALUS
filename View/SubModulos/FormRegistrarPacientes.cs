using _012IP_BE;
using _012IP_BLL;
using _012IP_DAL;
using BE;
using Security_and_Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _012IP_View.SubModulos
{
    public partial class FormRegistrarPacientes : Form, IObserver
    {
        public FormRegistrarPacientes()
        {
            InitializeComponent();
            pacienteBLL = new PacienteBLL();
        }
        PacienteBLL pacienteBLL;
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
                    mensaje.AppendLine($"{LanguageManager.Instance.GetTraduction("ElCampoRP")} \"{LanguageManager.Instance.GetTraduction(nombreCampo)}\" {LanguageManager.Instance.GetTraduction("EstaVacioRP")}");
                    if (primerInvalido == null) primerInvalido = txt;
                    hayVacios = true;
                }
                else if (c is ComboBox cb && cb.SelectedIndex == -1)
                {
                    mensaje.AppendLine($"{LanguageManager.Instance.GetTraduction("ElCampoRP")} \"{LanguageManager.Instance.GetTraduction(nombreCampo)}\" {LanguageManager.Instance.GetTraduction("NoFueSeleccionadoRP")}");
                    if (primerInvalido == null) primerInvalido = cb;
                    hayVacios = true;
                }
                else if (c is DateTimePicker dtp && dtp.Value == dtp.MinDate)
                {
                    mensaje.AppendLine($"{LanguageManager.Instance.GetTraduction("ElCampoRP")} \"{LanguageManager.Instance.GetTraduction(nombreCampo)}\" {LanguageManager.Instance.GetTraduction("NoTieneUnaFechaValidaRP")}");
                    if (primerInvalido == null) primerInvalido = dtp;
                    hayVacios = true;
                }
            }

            if (hayVacios)
            {
                MessageBox.Show(mensaje.ToString(), LanguageManager.Instance.GetTraduction("FaltanCompletarCamposRP"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                primerInvalido?.Focus(); // Enfocar el primer campo con error
            }

            return !hayVacios; // true si está todo bien
        }
        private void ClearControles()
        {
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtDNI.Text = string.Empty;
            dtFechaNacimiento.Value = DateTime.Today;
            cbGenero.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelefono.Text = string.Empty;
        }
        private PacienteBE ValidarCamposPaciente()
        {
            // Validaciones de campos
            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string dni = txtDNI.Text.Trim();
            string genero = cbGenero.Text.Trim();
            string email = txtEmail.Text.Trim();
            string fechaTexto = dtFechaNacimiento.Text.Trim();
            string telefonoTexto = txtTelefono.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || nombre.Length < 3)
                throw new Exception(LanguageManager.Instance.GetTraduction("ElNombreDebeTenerAlMenos3CaracteresRP"));

            if (string.IsNullOrWhiteSpace(apellido) || apellido.Length < 3)
                throw new Exception(LanguageManager.Instance.GetTraduction("ElApellidoDebeTenerAlMenos3CaracteresRP"));

            if (!Regex.IsMatch(dni, @"^\d{8}$"))
                throw new Exception(LanguageManager.Instance.GetTraduction("ElDNIDebeTenerExactamente8DigitosRP"));

            if (!DateTime.TryParse(fechaTexto, out DateTime fechaNacimiento))
                throw new Exception(LanguageManager.Instance.GetTraduction("LaFechaNacimientoNoEsValidaRP"));

            if (fechaNacimiento > DateTime.Now)
                throw new Exception(LanguageManager.Instance.GetTraduction("LaFechaDeNacimientoNoPuedeSerFuturaRP"));

            if (string.IsNullOrWhiteSpace(genero))
                throw new Exception(LanguageManager.Instance.GetTraduction("DebeSeleccionarUnGeneroRP"));

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception(LanguageManager.Instance.GetTraduction("ElEmailNoTieneUnFormatoValidoRP"));

            if (!Decimal.TryParse(telefonoTexto, out decimal telefono))
                throw new Exception(LanguageManager.Instance.GetTraduction("ElTelefonoDebeSerNumericoRP"));

            // Crear y devolver el paciente validado
            return new PacienteBE(nombre, apellido, dni, Convert.ToDateTime(fechaNacimiento), genero, email, Convert.ToDecimal(telefono));

        }


        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_012IP_ValidarCamposVacios(txtNombre, txtApellido, txtDNI, cbGenero, dtFechaNacimiento, txtEmail, txtTelefono))
                {
                    PacienteBE paciente = ValidarCamposPaciente();
                    if (paciente != null)
                    {
                        pacienteBLL.RegistrarPaciente(paciente);
                        MessageBox.Show(LanguageManager.Instance.GetTraduction("PacienteRegistradoRP"));
                        ClearControles();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            ClearControles();
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            lblNombreRP.Text = lenguaje.GetTraduction("lblNombreRP");
            lblApellidoRP.Text = lenguaje.GetTraduction("lblApellidoRP");
            lblDNIRP.Text = lenguaje.GetTraduction("lblDNIRP");
            lblFechaNacimientoRP.Text = lenguaje.GetTraduction("lblFechaNacimientoRP");
            lblGeneroRP.Text = lenguaje.GetTraduction("lblGeneroRP");
            lblEmailRP.Text = lenguaje.GetTraduction("lblEmailRP");
            lblTelefonoRP.Text = lenguaje.GetTraduction("lblTelefonoRP");
            btnGuardarRP.Text = lenguaje.GetTraduction("btnGuardarRP");
            btnCancelarRP.Text = lenguaje.GetTraduction("btnCancelarRP");
        }

        private void FormRegistrarPacientes_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            LanguageManager.Instance.NotificarObservadores();
        }
    }
}
