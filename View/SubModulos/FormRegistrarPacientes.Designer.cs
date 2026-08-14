namespace _012IP_View.SubModulos
{
    partial class FormRegistrarPacientes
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
            txtNombre = new TextBox();
            lblNombreRP = new Label();
            btnCancelarRP = new Button();
            btnGuardarRP = new Button();
            txtApellido = new TextBox();
            lblApellidoRP = new Label();
            txtDNI = new TextBox();
            lblDNIRP = new Label();
            lblFechaNacimientoRP = new Label();
            txtEmail = new TextBox();
            lblEmailRP = new Label();
            txtTelefono = new TextBox();
            lblTelefonoRP = new Label();
            dtFechaNacimiento = new DateTimePicker();
            lblGeneroRP = new Label();
            cbGenero = new ComboBox();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Anchor = AnchorStyles.None;
            txtNombre.BackColor = Color.FromArgb(192, 255, 192);
            txtNombre.Cursor = Cursors.IBeam;
            txtNombre.Location = new Point(135, 75);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(180, 23);
            txtNombre.TabIndex = 4;
            txtNombre.Tag = "TGNombreRP";
            // 
            // lblNombreRP
            // 
            lblNombreRP.Anchor = AnchorStyles.None;
            lblNombreRP.AutoSize = true;
            lblNombreRP.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNombreRP.Location = new Point(135, 51);
            lblNombreRP.Name = "lblNombreRP";
            lblNombreRP.Size = new Size(68, 21);
            lblNombreRP.TabIndex = 3;
            lblNombreRP.Text = "Nombre";
            // 
            // btnCancelarRP
            // 
            btnCancelarRP.Anchor = AnchorStyles.None;
            btnCancelarRP.BackColor = Color.SeaGreen;
            btnCancelarRP.Cursor = Cursors.Hand;
            btnCancelarRP.FlatAppearance.BorderColor = Color.Teal;
            btnCancelarRP.FlatAppearance.BorderSize = 20;
            btnCancelarRP.FlatAppearance.CheckedBackColor = Color.Teal;
            btnCancelarRP.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnCancelarRP.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnCancelarRP.Location = new Point(135, 468);
            btnCancelarRP.Name = "btnCancelarRP";
            btnCancelarRP.Size = new Size(180, 32);
            btnCancelarRP.TabIndex = 21;
            btnCancelarRP.Text = "Cancelar";
            btnCancelarRP.UseVisualStyleBackColor = false;
            btnCancelarRP.Click += btnCancelar_Click;
            // 
            // btnGuardarRP
            // 
            btnGuardarRP.Anchor = AnchorStyles.None;
            btnGuardarRP.BackColor = Color.SeaGreen;
            btnGuardarRP.Cursor = Cursors.Hand;
            btnGuardarRP.FlatAppearance.BorderColor = Color.Teal;
            btnGuardarRP.FlatAppearance.BorderSize = 20;
            btnGuardarRP.FlatAppearance.CheckedBackColor = Color.Teal;
            btnGuardarRP.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnGuardarRP.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnGuardarRP.Location = new Point(135, 430);
            btnGuardarRP.Name = "btnGuardarRP";
            btnGuardarRP.Size = new Size(180, 32);
            btnGuardarRP.TabIndex = 20;
            btnGuardarRP.Text = "Guardar";
            btnGuardarRP.UseVisualStyleBackColor = false;
            btnGuardarRP.Click += btnGuardar_Click;
            // 
            // txtApellido
            // 
            txtApellido.Anchor = AnchorStyles.None;
            txtApellido.BackColor = Color.FromArgb(192, 255, 192);
            txtApellido.Cursor = Cursors.IBeam;
            txtApellido.Location = new Point(135, 125);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(180, 23);
            txtApellido.TabIndex = 23;
            txtApellido.Tag = "TGApellidoRP";
            // 
            // lblApellidoRP
            // 
            lblApellidoRP.Anchor = AnchorStyles.None;
            lblApellidoRP.AutoSize = true;
            lblApellidoRP.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblApellidoRP.Location = new Point(135, 101);
            lblApellidoRP.Name = "lblApellidoRP";
            lblApellidoRP.Size = new Size(67, 21);
            lblApellidoRP.TabIndex = 22;
            lblApellidoRP.Text = "Apellido";
            // 
            // txtDNI
            // 
            txtDNI.Anchor = AnchorStyles.None;
            txtDNI.BackColor = Color.FromArgb(192, 255, 192);
            txtDNI.Cursor = Cursors.IBeam;
            txtDNI.Location = new Point(135, 175);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(180, 23);
            txtDNI.TabIndex = 25;
            txtDNI.Tag = "TGDNIRP";
            // 
            // lblDNIRP
            // 
            lblDNIRP.Anchor = AnchorStyles.None;
            lblDNIRP.AutoSize = true;
            lblDNIRP.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDNIRP.Location = new Point(135, 151);
            lblDNIRP.Name = "lblDNIRP";
            lblDNIRP.Size = new Size(37, 21);
            lblDNIRP.TabIndex = 24;
            lblDNIRP.Text = "DNI";
            // 
            // lblFechaNacimientoRP
            // 
            lblFechaNacimientoRP.Anchor = AnchorStyles.None;
            lblFechaNacimientoRP.AutoSize = true;
            lblFechaNacimientoRP.Font = new Font("Segoe UI", 12F);
            lblFechaNacimientoRP.Location = new Point(135, 201);
            lblFechaNacimientoRP.Name = "lblFechaNacimientoRP";
            lblFechaNacimientoRP.Size = new Size(152, 21);
            lblFechaNacimientoRP.TabIndex = 26;
            lblFechaNacimientoRP.Text = "Fecha de nacimiento";
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.None;
            txtEmail.BackColor = Color.FromArgb(192, 255, 192);
            txtEmail.Cursor = Cursors.IBeam;
            txtEmail.Location = new Point(135, 325);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(180, 23);
            txtEmail.TabIndex = 29;
            txtEmail.Tag = "TGEmailRP";
            // 
            // lblEmailRP
            // 
            lblEmailRP.Anchor = AnchorStyles.None;
            lblEmailRP.AutoSize = true;
            lblEmailRP.Font = new Font("Segoe UI", 12F);
            lblEmailRP.Location = new Point(135, 301);
            lblEmailRP.Name = "lblEmailRP";
            lblEmailRP.Size = new Size(48, 21);
            lblEmailRP.TabIndex = 28;
            lblEmailRP.Text = "Email";
            // 
            // txtTelefono
            // 
            txtTelefono.Anchor = AnchorStyles.None;
            txtTelefono.BackColor = Color.FromArgb(192, 255, 192);
            txtTelefono.Cursor = Cursors.IBeam;
            txtTelefono.Location = new Point(135, 375);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(180, 23);
            txtTelefono.TabIndex = 31;
            txtTelefono.Tag = "TGTelefonoRP";
            // 
            // lblTelefonoRP
            // 
            lblTelefonoRP.Anchor = AnchorStyles.None;
            lblTelefonoRP.AutoSize = true;
            lblTelefonoRP.Font = new Font("Segoe UI", 12F);
            lblTelefonoRP.Location = new Point(135, 351);
            lblTelefonoRP.Name = "lblTelefonoRP";
            lblTelefonoRP.Size = new Size(68, 21);
            lblTelefonoRP.TabIndex = 30;
            lblTelefonoRP.Text = "Telefono";
            // 
            // dtFechaNacimiento
            // 
            dtFechaNacimiento.Anchor = AnchorStyles.None;
            dtFechaNacimiento.Location = new Point(135, 225);
            dtFechaNacimiento.Name = "dtFechaNacimiento";
            dtFechaNacimiento.Size = new Size(180, 23);
            dtFechaNacimiento.TabIndex = 32;
            dtFechaNacimiento.Tag = "TGFechaNacimientoRP";
            // 
            // lblGeneroRP
            // 
            lblGeneroRP.Anchor = AnchorStyles.None;
            lblGeneroRP.AutoSize = true;
            lblGeneroRP.Font = new Font("Segoe UI", 12F);
            lblGeneroRP.Location = new Point(135, 251);
            lblGeneroRP.Name = "lblGeneroRP";
            lblGeneroRP.Size = new Size(61, 21);
            lblGeneroRP.TabIndex = 33;
            lblGeneroRP.Text = "Genero";
            // 
            // cbGenero
            // 
            cbGenero.Anchor = AnchorStyles.None;
            cbGenero.BackColor = Color.FromArgb(192, 255, 192);
            cbGenero.FormattingEnabled = true;
            cbGenero.Items.AddRange(new object[] { "Masculino", "Femenino" });
            cbGenero.Location = new Point(135, 275);
            cbGenero.Name = "cbGenero";
            cbGenero.Size = new Size(180, 23);
            cbGenero.TabIndex = 34;
            cbGenero.Tag = "TGRolRP";
            // 
            // FormRegistrarPacientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 550);
            Controls.Add(cbGenero);
            Controls.Add(lblGeneroRP);
            Controls.Add(dtFechaNacimiento);
            Controls.Add(txtTelefono);
            Controls.Add(lblTelefonoRP);
            Controls.Add(txtEmail);
            Controls.Add(lblEmailRP);
            Controls.Add(lblFechaNacimientoRP);
            Controls.Add(txtDNI);
            Controls.Add(lblDNIRP);
            Controls.Add(txtApellido);
            Controls.Add(lblApellidoRP);
            Controls.Add(btnCancelarRP);
            Controls.Add(btnGuardarRP);
            Controls.Add(txtNombre);
            Controls.Add(lblNombreRP);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(450, 550);
            Name = "FormRegistrarPacientes";
            Text = "FormRegistrarPacientes";
            Load += FormRegistrarPacientes_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private Label lblNombreRP;
        private Button btnCancelarRP;
        private Button btnGuardarRP;
        private TextBox txtApellido;
        private Label lblApellidoRP;
        private TextBox txtDNI;
        private Label lblDNIRP;
        private Label lblFechaNacimientoRP;
        private TextBox txtEmail;
        private Label lblEmailRP;
        private TextBox txtTelefono;
        private Label lblTelefonoRP;
        private DateTimePicker dtFechaNacimiento;
        private Label lblGeneroRP;
        private ComboBox cbGenero;
    }
}