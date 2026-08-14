using _012IP_BE;
using _012IP_BLL;
using BE;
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
    public partial class FormReservarTurno : Form, IObserver
    {
        public FormReservarTurno()
        {
            InitializeComponent();
            medicoBLL = new MedicoBLL();
            pacienteBLL = new PacienteBLL();
            reservaBLL = new ReservaBLL();
            Mostrar(dgvMedico, medicoBLL.ListarMedico());
            Mostrar(dgvPaciente, pacienteBLL.ListarPaciente());
            Mostrar(dgvReserva, reservaBLL.ListarTodasReservas());
            dtFecha.MinDate = DateTime.Today.AddDays(1);
        }
        _012IP_UserAction userAction;
        MedicoBLL medicoBLL;
        PacienteBLL pacienteBLL;
        ReservaBLL reservaBLL;
        public void Mostrar(DataGridView dgv, object obj)
        {
            dgv.DataSource = null;
            dgv.DataSource = obj;
        }

        private void btnReservar_Click(object sender, EventArgs e)
        {
            userAction = _012IP_UserAction.Add;
            _012IP_EnabledControls(btnAplicarRT, btnCancelarRT, btnReservar, btnCancelarReserva, btnReprogramar, cbEspecialidad, cbTurno, dtFecha, rbTodos, rbConfirmados, rbReprogramados, rbCancelados, rbFinalizados, txtBuscadorReserva, txtBuscadorDoctor, txtBuscadorPaciente);
        }
        private void _012IP_EnabledControls(params Control[] controls)
        {
            foreach (Control b in controls)
            {
                if (b is Button || b is RadioButton)
                {
                    b.Enabled = !b.Enabled;
                }
                else
                {
                    b.Enabled = !b.Enabled;
                    b.Text = null;
                }
            }
        }



        private void btnReprogramar_Click(object sender, EventArgs e)
        {
            userAction = _012IP_UserAction.Modify;
            _012IP_EnabledControls(btnAplicarRT, btnCancelarRT, btnReservar, btnCancelarReserva, btnReprogramar, cbTurno, dtFecha, rbTodos, rbConfirmados, rbReprogramados, rbCancelados, rbFinalizados, txtBuscadorDoctor, txtBuscadorPaciente);
        }

        private void btnCancelarReserva_Click(object sender, EventArgs e)
        {
            userAction = _012IP_UserAction.Delete;
            _012IP_EnabledControls(btnAplicarRT, btnCancelarRT, btnReservar, btnCancelarReserva, btnReprogramar, rbTodos, rbConfirmados, rbReprogramados, rbCancelados, rbFinalizados, txtBuscadorDoctor, txtBuscadorPaciente);
        }
        private void btnAplicar_Click(object sender, EventArgs e)
        {
            try
            {
                switch (userAction)
                {
                    case _012IP_UserAction.Add:
                        if (dgvPaciente.SelectedRows.Count > 0 && dgvMedico.SelectedRows.Count > 0 && _012IP_ValidarCamposVacios(cbEspecialidad, cbTurno, dtFecha))
                        {
                            PacienteBE paciente = dgvPaciente.SelectedRows[0].DataBoundItem as PacienteBE;
                            MedicoBE medico = dgvMedico.SelectedRows[0].DataBoundItem as MedicoBE;
                            if (ValidarReservasMax(paciente, medico))
                            {
                                reservaBLL.RegistrarReserva(new ReservaBE(GenerarCodigo(), paciente.DNI, medico.DNI, cbEspecialidad.Text, Convert.ToDateTime(dtFecha.Text), cbTurno.Text, "Confirmado"));
                                _012IP_EnabledControls(btnAplicarRT, btnCancelarRT, btnReservar, btnCancelarReserva, btnReprogramar, cbEspecialidad, cbTurno, dtFecha, rbTodos, rbConfirmados, rbReprogramados, rbCancelados, rbFinalizados, txtBuscadorReserva, txtBuscadorDoctor, txtBuscadorPaciente);
                                Mostrar(dgvReserva, reservaBLL.ListarTodasReservas());
                            }
                            else
                            {
                                _012IP_EnabledControls(btnAplicarRT, btnCancelarRT, btnReservar, btnCancelarReserva, btnReprogramar, cbEspecialidad, cbTurno, dtFecha, rbTodos, rbConfirmados, rbReprogramados, rbCancelados, rbFinalizados);
                                Mostrar(dgvReserva, reservaBLL.ListarTodasReservas());
                            }

                        }
                        break;
                    case _012IP_UserAction.Delete:
                        if (dgvReserva.SelectedRows.Count > 0 && MessageBox.Show($"{LanguageManager.Instance.GetTraduction("DeseaCancelarLaReservaRT")} {(dgvReserva.SelectedRows[0].DataBoundItem as ReservaBE).CodigoTurno}?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            if ((dgvReserva.SelectedRows[0].DataBoundItem as ReservaBE).Estado != "Cancelado")
                            {
                                reservaBLL.CancelarReserva((dgvReserva.SelectedRows[0].DataBoundItem as ReservaBE).CodigoTurno);
                                _012IP_EnabledControls(btnAplicarRT, btnCancelarRT, btnReservar, btnCancelarReserva, btnReprogramar, rbTodos, rbConfirmados, rbReprogramados, rbCancelados, rbFinalizados, txtBuscadorDoctor, txtBuscadorPaciente);
                                Mostrar(dgvReserva, reservaBLL.ListarTodasReservas());
                            }
                            else
                            {
                                MessageBox.Show(LanguageManager.Instance.GetTraduction("ReservaYaEstaCanceladaRT"));
                                _012IP_EnabledControls(btnAplicarRT, btnCancelarRT, btnReservar, btnCancelarReserva, btnReprogramar, rbTodos, rbConfirmados, rbReprogramados, rbCancelados, rbFinalizados, txtBuscadorDoctor, txtBuscadorPaciente);
                                Mostrar(dgvReserva, reservaBLL.ListarTodasReservas());
                            }
                        }
                        else
                        {
                            MessageBox.Show(LanguageManager.Instance.GetTraduction("SeleccioneUnaReservaParaCancelarRT"));
                        }
                        break;
                    case _012IP_UserAction.Modify:
                        if (dgvReserva.SelectedRows.Count > 0 && _012IP_ValidarCamposVacios(dtFecha, cbTurno))
                        {
                            if ((dgvReserva.SelectedRows[0].DataBoundItem as ReservaBE).Estado != "Cancelado" && (dgvReserva.SelectedRows[0].DataBoundItem as ReservaBE).Estado != "Reprogramado" && (dgvReserva.SelectedRows[0].DataBoundItem as ReservaBE).Estado != "Finalizado")
                            {
                                reservaBLL.ReprogramarReserva((dgvReserva.SelectedRows[0].DataBoundItem as ReservaBE).CodigoTurno, Convert.ToDateTime(dtFecha.Text), cbTurno.Text);
                                _012IP_EnabledControls(btnAplicarRT, btnCancelarRT, btnReservar, btnCancelarReserva, btnReprogramar, cbTurno, dtFecha, rbTodos, rbConfirmados, rbReprogramados, rbCancelados, rbFinalizados, txtBuscadorDoctor, txtBuscadorPaciente);
                                Mostrar(dgvReserva, reservaBLL.ListarTodasReservas());
                            }
                            else
                            {
                                MessageBox.Show(LanguageManager.Instance.GetTraduction("NoSePuedeReprogramarUnaReservaEnEstadoCanceladoFinalizadoReprogramadoRT"));
                                _012IP_EnabledControls(btnAplicarRT, btnCancelarRT, btnReservar, btnCancelarReserva, btnReprogramar, cbTurno, dtFecha, rbTodos, rbConfirmados, rbReprogramados, rbCancelados, rbFinalizados, txtBuscadorDoctor, txtBuscadorPaciente);
                                Mostrar(dgvReserva, reservaBLL.ListarTodasReservas());
                            }
                        }
                        break;
                    case _012IP_UserAction.UnBlock:
                        break;
                    case _012IP_UserAction.Consult:
                        break;
                    default:
                        break;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private string GenerarCodigo() => "SLS-" + Guid.NewGuid().ToString("N").Substring(0, 2).ToUpper() + reservaBLL.ListarTodasReservas().Count;

        public bool ValidarReservasMax(PacienteBE paciente, MedicoBE medico)
        {
            try
            {
                if (reservaBLL.ListarTodasReservas().Where(x => x.PacienteDNI == paciente.DNI && x.Estado == "Confirmado" || x.Estado == "Reprogramado").Count() < 3)
                {
                    if (reservaBLL.ListarTodasReservas().Where(x => x.MedicoDNI == medico.DNI).Count() < 6)
                    {
                        return true;
                    }
                    else
                    {
                        MessageBox.Show(LanguageManager.Instance.GetTraduction("ElMedicoNoTieneCuposDisponiblesLimite6ReservasRT"));
                        return false;
                    }

                }
                else
                {
                    MessageBox.Show(LanguageManager.Instance.GetTraduction("ElPacienteYaTiene3ReservasActivasRT"));
                    return false;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        // agregar validacion de fecha que sea distinta a sus otras 2 reservas y que sean diferentes al tipo de especialidad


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
                    mensaje.AppendLine($"{LanguageManager.Instance.GetTraduction("ElCampoRT")} \"{LanguageManager.Instance.GetTraduction(nombreCampo)}\" {LanguageManager.Instance.GetTraduction("EstaVacioRT")}");
                    if (primerInvalido == null) primerInvalido = txt;
                    hayVacios = true;
                }
                else if (c is ComboBox cb && cb.SelectedIndex == -1)
                {
                    mensaje.AppendLine($"{LanguageManager.Instance.GetTraduction("ElCampoRT")} \"{LanguageManager.Instance.GetTraduction(nombreCampo)}\" {LanguageManager.Instance.GetTraduction("NoFueSeleccionadoRT")}");
                    if (primerInvalido == null) primerInvalido = cb;
                    hayVacios = true;
                }
                else if (c is DateTimePicker dtp && !dtp.Checked) // requiere ShowCheckBox = true
                {
                    mensaje.AppendLine($"{LanguageManager.Instance.GetTraduction("ElCampoRT")} \"{LanguageManager.Instance.GetTraduction(nombreCampo)}\" {LanguageManager.Instance.GetTraduction("NoTieneFechaSeleccionadaRT")}");
                    if (primerInvalido == null) primerInvalido = dtp;
                    hayVacios = true;
                }

            }

            if (hayVacios)
            {
                MessageBox.Show(mensaje.ToString(), LanguageManager.Instance.GetTraduction("FaltaCompletarCamposRT"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                primerInvalido?.Focus();
            }

            return !hayVacios;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            btnAplicarRT.Enabled = false;
            btnCancelarRT.Enabled = false;
            btnReservar.Enabled = true;
            btnReprogramar.Enabled = true;
            btnCancelarReserva.Enabled = true;
            cbEspecialidad.Enabled = false;
            cbTurno.Enabled = false;
            dtFecha.Enabled = false;
            rbTodos.Enabled = true;
            rbConfirmados.Enabled = true;
            rbCancelados.Enabled = true;
            rbReprogramados.Enabled = true;
            rbFinalizados.Enabled = true;
            txtBuscadorReserva.Enabled = true;
            txtBuscadorDoctor.Enabled = true;
            txtBuscadorPaciente.Enabled = true;

            Mostrar(dgvMedico, medicoBLL.ListarMedico());
            Mostrar(dgvPaciente, pacienteBLL.ListarPaciente());
            Mostrar(dgvReserva, reservaBLL.ListarTodasReservas());

        }

        private void rbTodos_CheckedChanged(object sender, EventArgs e)
        {
            Mostrar(dgvReserva, reservaBLL.ListarTodasReservas());
        }

        private void rbConfirmados_CheckedChanged(object sender, EventArgs e)
        {
            Mostrar(dgvReserva, reservaBLL.ListarTodasReservas().Where(x => x.Estado == "Confirmado").ToList());
        }

        private void rbReprogramados_CheckedChanged(object sender, EventArgs e)
        {
            Mostrar(dgvReserva, reservaBLL.ListarTodasReservas().Where(x => x.Estado == "Reprogramado").ToList());
        }

        private void rbFinalizados_CheckedChanged(object sender, EventArgs e)
        {
            Mostrar(dgvReserva, reservaBLL.ListarTodasReservas().Where(x => x.Estado == "Finalizado").ToList());
        }

        private void rbCancelados_CheckedChanged(object sender, EventArgs e)
        {
            Mostrar(dgvReserva, reservaBLL.ListarTodasReservas().Where(x => x.Estado == "Cancelado").ToList());
        }

        private void txtBuscadorReserva_TextChanged(object sender, EventArgs e)
        {
            Mostrar(dgvReserva, reservaBLL.Buscar(txtBuscadorReserva.Text));
        }

        private void txtBuscadorDoctor_TextChanged(object sender, EventArgs e)
        {
            Mostrar(dgvMedico, medicoBLL.Buscar(txtBuscadorDoctor.Text));
        }

        private void txtBuscadorPaciente_TextChanged(object sender, EventArgs e)
        {
            Mostrar(dgvPaciente, pacienteBLL.Buscar(txtBuscadorPaciente.Text));
        }

        private void cbEspecialidad_SelectedIndexChanged(object sender, EventArgs e)
        {
            Mostrar(dgvMedico, medicoBLL.Buscar(cbEspecialidad.Text));
        }

        public void Actualizar(LanguageManager lenguaje)
        {
            btnReservar.Text = lenguaje.GetTraduction("btnReservar");
            btnReprogramar.Text = lenguaje.GetTraduction("btnReprogramar");
            btnCancelarReserva.Text = lenguaje.GetTraduction("btnCancelarReserva");
            lblBuscadorReserva.Text = lenguaje.GetTraduction("lblBuscadorReserva");
            lblBuscadorDoctor.Text = lenguaje.GetTraduction("lblBuscadorDoctor");
            lblBuscarPaciente.Text = lenguaje.GetTraduction("lblBuscarPaciente");
            btnAplicarRT.Text = lenguaje.GetTraduction("btnAplicarRT");
            btnCancelarRT.Text = lenguaje.GetTraduction("btnCancelarRT");
            rbTodos.Text = lenguaje.GetTraduction("rbTodos");
            rbConfirmados.Text = lenguaje.GetTraduction("rbConfirmados");
            rbReprogramados.Text = lenguaje.GetTraduction("rbReprogramados");
            rbCancelados.Text = lenguaje.GetTraduction("rbCancelados");
            rbFinalizados.Text = lenguaje.GetTraduction("rbFinalizados");
            lblEspecialidad.Text = lenguaje.GetTraduction("lblEspecialidad");
            lblFechaTurno.Text = lenguaje.GetTraduction("lblFechaTurno");
            lblTurnoRT.Text = lenguaje.GetTraduction("lblTurnoRT");

        }

        private void FormReservarTurno_Load(object sender, EventArgs e)
        {
            LanguageManager.Instance.AgregarObservador(this);
            LanguageManager.Instance.NotificarObservadores();
        }
    }
}
