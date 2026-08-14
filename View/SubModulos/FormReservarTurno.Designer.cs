namespace _012IP_View.SubModulos
{
    partial class FormReservarTurno
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            rbFinalizados = new RadioButton();
            rbCancelados = new RadioButton();
            rbReprogramados = new RadioButton();
            rbConfirmados = new RadioButton();
            rbTodos = new RadioButton();
            lblTurnoRT = new Label();
            btnCancelarRT = new Button();
            btnAplicarRT = new Button();
            cbTurno = new ComboBox();
            lblEspecialidad = new Label();
            dtFecha = new DateTimePicker();
            lblFechaTurno = new Label();
            cbEspecialidad = new ComboBox();
            panel2 = new Panel();
            btnReprogramar = new Button();
            btnReservar = new Button();
            btnCancelarReserva = new Button();
            panel3 = new Panel();
            dgvPaciente = new DataGridView();
            txtBuscadorPaciente = new TextBox();
            lblBuscarPaciente = new Label();
            panel5 = new Panel();
            dgvMedico = new DataGridView();
            txtBuscadorDoctor = new TextBox();
            lblBuscadorDoctor = new Label();
            panel4 = new Panel();
            dgvReserva = new DataGridView();
            txtBuscadorReserva = new TextBox();
            lblBuscadorReserva = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPaciente).BeginInit();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedico).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReserva).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(rbFinalizados);
            panel1.Controls.Add(rbCancelados);
            panel1.Controls.Add(rbReprogramados);
            panel1.Controls.Add(rbConfirmados);
            panel1.Controls.Add(rbTodos);
            panel1.Controls.Add(lblTurnoRT);
            panel1.Controls.Add(btnCancelarRT);
            panel1.Controls.Add(btnAplicarRT);
            panel1.Controls.Add(cbTurno);
            panel1.Controls.Add(lblEspecialidad);
            panel1.Controls.Add(dtFecha);
            panel1.Controls.Add(lblFechaTurno);
            panel1.Controls.Add(cbEspecialidad);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 500);
            panel1.Name = "panel1";
            panel1.Size = new Size(1000, 100);
            panel1.TabIndex = 0;
            // 
            // rbFinalizados
            // 
            rbFinalizados.Anchor = AnchorStyles.None;
            rbFinalizados.AutoSize = true;
            rbFinalizados.Location = new Point(511, 78);
            rbFinalizados.Name = "rbFinalizados";
            rbFinalizados.Size = new Size(78, 19);
            rbFinalizados.TabIndex = 44;
            rbFinalizados.TabStop = true;
            rbFinalizados.Text = "Finalizado";
            rbFinalizados.UseVisualStyleBackColor = true;
            rbFinalizados.CheckedChanged += rbFinalizados_CheckedChanged;
            // 
            // rbCancelados
            // 
            rbCancelados.Anchor = AnchorStyles.None;
            rbCancelados.AutoSize = true;
            rbCancelados.Location = new Point(511, 60);
            rbCancelados.Name = "rbCancelados";
            rbCancelados.Size = new Size(86, 19);
            rbCancelados.TabIndex = 43;
            rbCancelados.TabStop = true;
            rbCancelados.Text = "Cancelados";
            rbCancelados.UseVisualStyleBackColor = true;
            rbCancelados.CheckedChanged += rbCancelados_CheckedChanged;
            // 
            // rbReprogramados
            // 
            rbReprogramados.Anchor = AnchorStyles.None;
            rbReprogramados.AutoSize = true;
            rbReprogramados.Location = new Point(511, 41);
            rbReprogramados.Name = "rbReprogramados";
            rbReprogramados.Size = new Size(109, 19);
            rbReprogramados.TabIndex = 42;
            rbReprogramados.TabStop = true;
            rbReprogramados.Text = "Reprogramados";
            rbReprogramados.UseVisualStyleBackColor = true;
            rbReprogramados.CheckedChanged += rbReprogramados_CheckedChanged;
            // 
            // rbConfirmados
            // 
            rbConfirmados.Anchor = AnchorStyles.None;
            rbConfirmados.AutoSize = true;
            rbConfirmados.Location = new Point(511, 22);
            rbConfirmados.Name = "rbConfirmados";
            rbConfirmados.Size = new Size(94, 19);
            rbConfirmados.TabIndex = 41;
            rbConfirmados.TabStop = true;
            rbConfirmados.Text = "Confirmados";
            rbConfirmados.UseVisualStyleBackColor = true;
            rbConfirmados.CheckedChanged += rbConfirmados_CheckedChanged;
            // 
            // rbTodos
            // 
            rbTodos.Anchor = AnchorStyles.None;
            rbTodos.AutoSize = true;
            rbTodos.Location = new Point(511, 3);
            rbTodos.Name = "rbTodos";
            rbTodos.Size = new Size(57, 19);
            rbTodos.TabIndex = 40;
            rbTodos.TabStop = true;
            rbTodos.Text = "Todos";
            rbTodos.UseVisualStyleBackColor = true;
            rbTodos.CheckedChanged += rbTodos_CheckedChanged;
            // 
            // lblTurnoRT
            // 
            lblTurnoRT.Anchor = AnchorStyles.None;
            lblTurnoRT.AutoSize = true;
            lblTurnoRT.Font = new Font("Segoe UI", 12F);
            lblTurnoRT.Location = new Point(757, 62);
            lblTurnoRT.Name = "lblTurnoRT";
            lblTurnoRT.Size = new Size(54, 21);
            lblTurnoRT.TabIndex = 39;
            lblTurnoRT.Text = "Turno:";
            // 
            // btnCancelarRT
            // 
            btnCancelarRT.Anchor = AnchorStyles.None;
            btnCancelarRT.BackColor = Color.SeaGreen;
            btnCancelarRT.Cursor = Cursors.Hand;
            btnCancelarRT.Enabled = false;
            btnCancelarRT.FlatAppearance.BorderColor = Color.Teal;
            btnCancelarRT.FlatAppearance.BorderSize = 20;
            btnCancelarRT.FlatAppearance.CheckedBackColor = Color.Teal;
            btnCancelarRT.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnCancelarRT.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnCancelarRT.Location = new Point(12, 47);
            btnCancelarRT.Name = "btnCancelarRT";
            btnCancelarRT.Size = new Size(180, 32);
            btnCancelarRT.TabIndex = 37;
            btnCancelarRT.Text = "Cancelar";
            btnCancelarRT.UseVisualStyleBackColor = false;
            btnCancelarRT.Click += btnCancelar_Click;
            // 
            // btnAplicarRT
            // 
            btnAplicarRT.Anchor = AnchorStyles.None;
            btnAplicarRT.BackColor = Color.SeaGreen;
            btnAplicarRT.Cursor = Cursors.Hand;
            btnAplicarRT.Enabled = false;
            btnAplicarRT.FlatAppearance.BorderColor = Color.Teal;
            btnAplicarRT.FlatAppearance.BorderSize = 20;
            btnAplicarRT.FlatAppearance.CheckedBackColor = Color.Teal;
            btnAplicarRT.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnAplicarRT.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnAplicarRT.Location = new Point(12, 9);
            btnAplicarRT.Name = "btnAplicarRT";
            btnAplicarRT.Size = new Size(180, 32);
            btnAplicarRT.TabIndex = 16;
            btnAplicarRT.Text = "Aplicar";
            btnAplicarRT.UseVisualStyleBackColor = false;
            btnAplicarRT.Click += btnAplicar_Click;
            // 
            // cbTurno
            // 
            cbTurno.Anchor = AnchorStyles.None;
            cbTurno.BackColor = Color.FromArgb(192, 255, 192);
            cbTurno.Enabled = false;
            cbTurno.FormattingEnabled = true;
            cbTurno.Items.AddRange(new object[] { "Mañana", "Tarde", "Noche" });
            cbTurno.Location = new Point(817, 64);
            cbTurno.Name = "cbTurno";
            cbTurno.Size = new Size(180, 23);
            cbTurno.TabIndex = 38;
            cbTurno.Tag = "TGTurnoRT";
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.Anchor = AnchorStyles.None;
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Font = new Font("Segoe UI", 12F);
            lblEspecialidad.Location = new Point(713, 8);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(98, 21);
            lblEspecialidad.TabIndex = 36;
            lblEspecialidad.Text = "Especialidad:";
            // 
            // dtFecha
            // 
            dtFecha.Anchor = AnchorStyles.None;
            dtFecha.Enabled = false;
            dtFecha.Location = new Point(817, 35);
            dtFecha.Name = "dtFecha";
            dtFecha.Size = new Size(180, 23);
            dtFecha.TabIndex = 34;
            dtFecha.Tag = "TGFechaTurnoRT";
            // 
            // lblFechaTurno
            // 
            lblFechaTurno.Anchor = AnchorStyles.None;
            lblFechaTurno.AutoSize = true;
            lblFechaTurno.Font = new Font("Segoe UI", 12F);
            lblFechaTurno.Location = new Point(695, 37);
            lblFechaTurno.Name = "lblFechaTurno";
            lblFechaTurno.Size = new Size(116, 21);
            lblFechaTurno.TabIndex = 33;
            lblFechaTurno.Text = "Fecha de turno:";
            // 
            // cbEspecialidad
            // 
            cbEspecialidad.Anchor = AnchorStyles.None;
            cbEspecialidad.BackColor = Color.FromArgb(192, 255, 192);
            cbEspecialidad.Enabled = false;
            cbEspecialidad.FormattingEnabled = true;
            cbEspecialidad.Items.AddRange(new object[] { "Clínica", "Pediatría", "Ginecología", "Dermatología", "Traumatología", "Cardiología" });
            cbEspecialidad.Location = new Point(817, 6);
            cbEspecialidad.Name = "cbEspecialidad";
            cbEspecialidad.Size = new Size(180, 23);
            cbEspecialidad.TabIndex = 14;
            cbEspecialidad.Tag = "TGEspecialidadRT";
            cbEspecialidad.SelectedIndexChanged += cbEspecialidad_SelectedIndexChanged;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnReprogramar);
            panel2.Controls.Add(btnReservar);
            panel2.Controls.Add(btnCancelarReserva);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1000, 100);
            panel2.TabIndex = 1;
            // 
            // btnReprogramar
            // 
            btnReprogramar.Anchor = AnchorStyles.None;
            btnReprogramar.BackColor = Color.SeaGreen;
            btnReprogramar.Cursor = Cursors.Hand;
            btnReprogramar.FlatAppearance.BorderColor = Color.Teal;
            btnReprogramar.FlatAppearance.BorderSize = 20;
            btnReprogramar.FlatAppearance.CheckedBackColor = Color.Teal;
            btnReprogramar.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnReprogramar.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnReprogramar.Location = new Point(192, 12);
            btnReprogramar.Name = "btnReprogramar";
            btnReprogramar.Size = new Size(180, 32);
            btnReprogramar.TabIndex = 17;
            btnReprogramar.Text = "Reprogramar reserva";
            btnReprogramar.UseVisualStyleBackColor = false;
            btnReprogramar.Click += btnReprogramar_Click;
            // 
            // btnReservar
            // 
            btnReservar.Anchor = AnchorStyles.None;
            btnReservar.BackColor = Color.SeaGreen;
            btnReservar.Cursor = Cursors.Hand;
            btnReservar.FlatAppearance.BorderColor = Color.Teal;
            btnReservar.FlatAppearance.BorderSize = 20;
            btnReservar.FlatAppearance.CheckedBackColor = Color.Teal;
            btnReservar.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnReservar.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnReservar.Location = new Point(6, 12);
            btnReservar.Name = "btnReservar";
            btnReservar.Size = new Size(180, 32);
            btnReservar.TabIndex = 15;
            btnReservar.Text = "Reservar";
            btnReservar.UseVisualStyleBackColor = false;
            btnReservar.Click += btnReservar_Click;
            // 
            // btnCancelarReserva
            // 
            btnCancelarReserva.Anchor = AnchorStyles.None;
            btnCancelarReserva.BackColor = Color.SeaGreen;
            btnCancelarReserva.Cursor = Cursors.Hand;
            btnCancelarReserva.FlatAppearance.BorderColor = Color.Teal;
            btnCancelarReserva.FlatAppearance.BorderSize = 20;
            btnCancelarReserva.FlatAppearance.CheckedBackColor = Color.Teal;
            btnCancelarReserva.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnCancelarReserva.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnCancelarReserva.Location = new Point(378, 12);
            btnCancelarReserva.Name = "btnCancelarReserva";
            btnCancelarReserva.Size = new Size(180, 32);
            btnCancelarReserva.TabIndex = 16;
            btnCancelarReserva.Text = "Cancelar reserva";
            btnCancelarReserva.UseVisualStyleBackColor = false;
            btnCancelarReserva.Click += btnCancelarReserva_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvPaciente);
            panel3.Controls.Add(txtBuscadorPaciente);
            panel3.Controls.Add(lblBuscarPaciente);
            panel3.Dock = DockStyle.Right;
            panel3.Location = new Point(805, 100);
            panel3.Name = "panel3";
            panel3.Size = new Size(195, 400);
            panel3.TabIndex = 2;
            // 
            // dgvPaciente
            // 
            dgvPaciente.AllowUserToAddRows = false;
            dgvPaciente.AllowUserToDeleteRows = false;
            dgvPaciente.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPaciente.Dock = DockStyle.Fill;
            dgvPaciente.Location = new Point(0, 38);
            dgvPaciente.Name = "dgvPaciente";
            dgvPaciente.ReadOnly = true;
            dgvPaciente.Size = new Size(195, 362);
            dgvPaciente.TabIndex = 5;
            // 
            // txtBuscadorPaciente
            // 
            txtBuscadorPaciente.BackColor = Color.FromArgb(192, 255, 192);
            txtBuscadorPaciente.Cursor = Cursors.IBeam;
            txtBuscadorPaciente.Dock = DockStyle.Top;
            txtBuscadorPaciente.Location = new Point(0, 15);
            txtBuscadorPaciente.Name = "txtBuscadorPaciente";
            txtBuscadorPaciente.Size = new Size(195, 23);
            txtBuscadorPaciente.TabIndex = 4;
            txtBuscadorPaciente.Tag = "Nombre";
            txtBuscadorPaciente.TextChanged += txtBuscadorPaciente_TextChanged;
            // 
            // lblBuscarPaciente
            // 
            lblBuscarPaciente.AutoSize = true;
            lblBuscarPaciente.Dock = DockStyle.Top;
            lblBuscarPaciente.Location = new Point(0, 0);
            lblBuscarPaciente.Name = "lblBuscarPaciente";
            lblBuscarPaciente.Size = new Size(90, 15);
            lblBuscarPaciente.TabIndex = 3;
            lblBuscarPaciente.Text = "Buscar Paciente";
            // 
            // panel5
            // 
            panel5.Controls.Add(dgvMedico);
            panel5.Controls.Add(txtBuscadorDoctor);
            panel5.Controls.Add(lblBuscadorDoctor);
            panel5.Dock = DockStyle.Right;
            panel5.Location = new Point(605, 100);
            panel5.Name = "panel5";
            panel5.Size = new Size(200, 400);
            panel5.TabIndex = 0;
            // 
            // dgvMedico
            // 
            dgvMedico.AllowUserToAddRows = false;
            dgvMedico.AllowUserToDeleteRows = false;
            dgvMedico.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMedico.Dock = DockStyle.Fill;
            dgvMedico.Location = new Point(0, 38);
            dgvMedico.Name = "dgvMedico";
            dgvMedico.ReadOnly = true;
            dgvMedico.Size = new Size(200, 362);
            dgvMedico.TabIndex = 8;
            // 
            // txtBuscadorDoctor
            // 
            txtBuscadorDoctor.BackColor = Color.FromArgb(192, 255, 192);
            txtBuscadorDoctor.Cursor = Cursors.IBeam;
            txtBuscadorDoctor.Dock = DockStyle.Top;
            txtBuscadorDoctor.Location = new Point(0, 15);
            txtBuscadorDoctor.Name = "txtBuscadorDoctor";
            txtBuscadorDoctor.Size = new Size(200, 23);
            txtBuscadorDoctor.TabIndex = 7;
            txtBuscadorDoctor.Tag = "Nombre";
            txtBuscadorDoctor.TextChanged += txtBuscadorDoctor_TextChanged;
            // 
            // lblBuscadorDoctor
            // 
            lblBuscadorDoctor.AutoSize = true;
            lblBuscadorDoctor.Dock = DockStyle.Top;
            lblBuscadorDoctor.Location = new Point(0, 0);
            lblBuscadorDoctor.Name = "lblBuscadorDoctor";
            lblBuscadorDoctor.Size = new Size(85, 15);
            lblBuscadorDoctor.TabIndex = 6;
            lblBuscadorDoctor.Text = "Buscar Medico";
            // 
            // panel4
            // 
            panel4.Controls.Add(dgvReserva);
            panel4.Controls.Add(txtBuscadorReserva);
            panel4.Controls.Add(lblBuscadorReserva);
            panel4.Dock = DockStyle.Fill;
            panel4.Location = new Point(0, 100);
            panel4.Name = "panel4";
            panel4.Size = new Size(605, 400);
            panel4.TabIndex = 3;
            // 
            // dgvReserva
            // 
            dgvReserva.AllowUserToAddRows = false;
            dgvReserva.AllowUserToDeleteRows = false;
            dgvReserva.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReserva.Dock = DockStyle.Fill;
            dgvReserva.Location = new Point(0, 38);
            dgvReserva.Name = "dgvReserva";
            dgvReserva.ReadOnly = true;
            dgvReserva.Size = new Size(605, 362);
            dgvReserva.TabIndex = 10;
            // 
            // txtBuscadorReserva
            // 
            txtBuscadorReserva.BackColor = Color.FromArgb(192, 255, 192);
            txtBuscadorReserva.Cursor = Cursors.IBeam;
            txtBuscadorReserva.Dock = DockStyle.Top;
            txtBuscadorReserva.Location = new Point(0, 15);
            txtBuscadorReserva.Name = "txtBuscadorReserva";
            txtBuscadorReserva.Size = new Size(605, 23);
            txtBuscadorReserva.TabIndex = 9;
            txtBuscadorReserva.Tag = "Nombre";
            txtBuscadorReserva.TextChanged += txtBuscadorReserva_TextChanged;
            // 
            // lblBuscadorReserva
            // 
            lblBuscadorReserva.AutoSize = true;
            lblBuscadorReserva.Dock = DockStyle.Top;
            lblBuscadorReserva.Location = new Point(0, 0);
            lblBuscadorReserva.Name = "lblBuscadorReserva";
            lblBuscadorReserva.Size = new Size(227, 15);
            lblBuscadorReserva.TabIndex = 8;
            lblBuscadorReserva.Text = "Buscar Reserva (Cod,Paciente, DNI,Turno)";
            // 
            // FormReservarTurno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(panel4);
            Controls.Add(panel5);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(1000, 600);
            Name = "FormReservarTurno";
            Text = "FormReservarTurno";
            Load += FormReservarTurno_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPaciente).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMedico).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReserva).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Button btnReservar;
        private TextBox txtBuscadorPaciente;
        private Label lblBuscarPaciente;
        private DataGridView dgvPaciente;
        private Panel panel5;
        private DataGridView dgvMedico;
        private TextBox txtBuscadorDoctor;
        private Label lblBuscadorDoctor;
        private Panel panel4;
        private DataGridView dgvReserva;
        private TextBox txtBuscadorReserva;
        private Label lblBuscadorReserva;
        private ComboBox cbEspecialidad;
        private Label lblEspecialidad;
        private DateTimePicker dtFecha;
        private Label lblFechaTurno;
        private Button btnAplicarRT;
        private Button btnCancelarRT;
        private Label lblTurnoRT;
        private ComboBox cbTurno;
        private Button btnReprogramar;
        private Button btnCancelarReserva;
        private RadioButton rbFinalizados;
        private RadioButton rbCancelados;
        private RadioButton rbReprogramados;
        private RadioButton rbConfirmados;
        private RadioButton rbTodos;
    }
}