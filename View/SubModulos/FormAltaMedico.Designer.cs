namespace _012IP_View.SubModulos
{
    partial class FormAltaMedico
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
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            dgvDoctor = new DataGridView();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            cbEspecialidad = new ComboBox();
            lblEspecialidad = new Label();
            cbTurno = new ComboBox();
            lblTurno = new Label();
            btnCancelar = new Button();
            btnAplicar = new Button();
            btnAlta = new Button();
            btnBaja = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDoctor).BeginInit();
            SuspendLayout();
            // 
            // dgvDoctor
            // 
            dgvDoctor.AllowUserToAddRows = false;
            dgvDoctor.AllowUserToDeleteRows = false;
            dgvDoctor.Anchor = AnchorStyles.None;
            dgvDoctor.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvDoctor.BackgroundColor = SystemColors.InactiveCaption;
            dgvDoctor.BorderStyle = BorderStyle.None;
            dgvDoctor.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = SystemColors.HotTrack;
            dataGridViewCellStyle7.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle7.ForeColor = Color.White;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvDoctor.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvDoctor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoctor.Cursor = Cursors.Hand;
            dgvDoctor.EnableHeadersVisualStyles = false;
            dgvDoctor.GridColor = Color.LightSlateGray;
            dgvDoctor.Location = new Point(12, 12);
            dgvDoctor.Name = "dgvDoctor";
            dgvDoctor.ReadOnly = true;
            dgvDoctor.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.LightSlateGray;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dgvDoctor.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dataGridViewCellStyle9.BackColor = Color.LightSlateGray;
            dataGridViewCellStyle9.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle9.SelectionBackColor = Color.SteelBlue;
            dgvDoctor.RowsDefaultCellStyle = dataGridViewCellStyle9;
            dgvDoctor.Size = new Size(544, 331);
            dgvDoctor.TabIndex = 14;
            // 
            // cbEspecialidad
            // 
            cbEspecialidad.Anchor = AnchorStyles.None;
            cbEspecialidad.BackColor = Color.FromArgb(192, 255, 192);
            cbEspecialidad.Enabled = false;
            cbEspecialidad.FormattingEnabled = true;
            cbEspecialidad.Items.AddRange(new object[] { "Clínica", "Pediatría", "Ginecología", "Dermatología", "Traumatología", "Cardiología" });
            cbEspecialidad.Location = new Point(562, 39);
            cbEspecialidad.Name = "cbEspecialidad";
            cbEspecialidad.Size = new Size(180, 23);
            cbEspecialidad.TabIndex = 36;
            cbEspecialidad.Tag = "TAGEspecialidadAM";
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.Anchor = AnchorStyles.None;
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Font = new Font("Segoe UI", 12F);
            lblEspecialidad.Location = new Point(562, 15);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(95, 21);
            lblEspecialidad.TabIndex = 35;
            lblEspecialidad.Text = "Especialidad";
            // 
            // cbTurno
            // 
            cbTurno.Anchor = AnchorStyles.None;
            cbTurno.BackColor = Color.FromArgb(192, 255, 192);
            cbTurno.Enabled = false;
            cbTurno.FormattingEnabled = true;
            cbTurno.Items.AddRange(new object[] { "Mañana", "Tarde", "Noche" });
            cbTurno.Location = new Point(562, 93);
            cbTurno.Name = "cbTurno";
            cbTurno.Size = new Size(180, 23);
            cbTurno.TabIndex = 38;
            cbTurno.Tag = "TAGTurnoAM";
            // 
            // lblTurno
            // 
            lblTurno.Anchor = AnchorStyles.None;
            lblTurno.AutoSize = true;
            lblTurno.Font = new Font("Segoe UI", 12F);
            lblTurno.Location = new Point(562, 69);
            lblTurno.Name = "lblTurno";
            lblTurno.Size = new Size(51, 21);
            lblTurno.TabIndex = 37;
            lblTurno.Text = "Turno";
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.None;
            btnCancelar.BackColor = Color.SeaGreen;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Enabled = false;
            btnCancelar.FlatAppearance.BorderColor = Color.Teal;
            btnCancelar.FlatAppearance.BorderSize = 20;
            btnCancelar.FlatAppearance.CheckedBackColor = Color.Teal;
            btnCancelar.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnCancelar.Location = new Point(376, 387);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(180, 32);
            btnCancelar.TabIndex = 40;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Anchor = AnchorStyles.None;
            btnAplicar.BackColor = Color.SeaGreen;
            btnAplicar.Cursor = Cursors.Hand;
            btnAplicar.Enabled = false;
            btnAplicar.FlatAppearance.BorderColor = Color.Teal;
            btnAplicar.FlatAppearance.BorderSize = 20;
            btnAplicar.FlatAppearance.CheckedBackColor = Color.Teal;
            btnAplicar.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnAplicar.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnAplicar.Location = new Point(376, 349);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(180, 32);
            btnAplicar.TabIndex = 39;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = false;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnAlta
            // 
            btnAlta.Anchor = AnchorStyles.None;
            btnAlta.BackColor = Color.SeaGreen;
            btnAlta.Cursor = Cursors.Hand;
            btnAlta.FlatAppearance.BorderColor = Color.Teal;
            btnAlta.FlatAppearance.BorderSize = 20;
            btnAlta.FlatAppearance.CheckedBackColor = Color.Teal;
            btnAlta.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnAlta.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnAlta.Location = new Point(562, 138);
            btnAlta.Name = "btnAlta";
            btnAlta.Size = new Size(180, 32);
            btnAlta.TabIndex = 41;
            btnAlta.Text = "Alta";
            btnAlta.UseVisualStyleBackColor = false;
            btnAlta.Click += btnAlta_Click;
            // 
            // btnBaja
            // 
            btnBaja.Anchor = AnchorStyles.None;
            btnBaja.BackColor = Color.SeaGreen;
            btnBaja.Cursor = Cursors.Hand;
            btnBaja.FlatAppearance.BorderColor = Color.Teal;
            btnBaja.FlatAppearance.BorderSize = 20;
            btnBaja.FlatAppearance.CheckedBackColor = Color.Teal;
            btnBaja.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnBaja.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnBaja.Location = new Point(562, 176);
            btnBaja.Name = "btnBaja";
            btnBaja.Size = new Size(180, 32);
            btnBaja.TabIndex = 42;
            btnBaja.Text = "Baja";
            btnBaja.UseVisualStyleBackColor = false;
            btnBaja.Click += btnBaja_Click;
            // 
            // FormAltaMedico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(936, 501);
            Controls.Add(btnBaja);
            Controls.Add(btnAlta);
            Controls.Add(btnCancelar);
            Controls.Add(btnAplicar);
            Controls.Add(cbTurno);
            Controls.Add(lblTurno);
            Controls.Add(cbEspecialidad);
            Controls.Add(lblEspecialidad);
            Controls.Add(dgvDoctor);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormAltaMedico";
            Text = "FormAltaDoctor";
            Load += FormAltaMedico_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDoctor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvDoctor;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private ComboBox cbEspecialidad;
        private Label lblEspecialidad;
        private ComboBox cbTurno;
        private Label lblTurno;
        private Button btnCancelar;
        private Button btnAplicar;
        private Button btnAlta;
        private Button btnBaja;
    }
}