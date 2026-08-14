namespace View.SubModulos
{
    partial class FormGestionarUsuario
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
            DataGridViewCellStyle dataGridViewCellStyle16 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle17 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle18 = new DataGridViewCellStyle();
            lblNombre = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            lblApellido = new Label();
            txtGmail = new TextBox();
            lblGmail = new Label();
            txtUsuario = new TextBox();
            lblNombreUsuario = new Label();
            txtDNI = new TextBox();
            lblDNI = new Label();
            lblRol = new Label();
            cbRol = new ComboBox();
            dataGridView1 = new DataGridView();
            btnCrear = new Button();
            btnDesbloquear = new Button();
            btnModificar = new Button();
            btnActDes = new Button();
            btnAplicar = new Button();
            btnCancelar = new Button();
            lblSubtitulo1 = new Label();
            lblModo = new Label();
            lblSubtitulo2 = new Label();
            lblNumeroUsuarios = new Label();
            rdbtnActivos = new RadioButton();
            rdbtnTodos = new RadioButton();
            pnEntradaDatos = new Panel();
            pnBotones = new Panel();
            pnTOP = new Panel();
            pnFILL = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            pnEntradaDatos.SuspendLayout();
            pnBotones.SuspendLayout();
            pnTOP.SuspendLayout();
            pnFILL.SuspendLayout();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(8, 14);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.FromArgb(192, 255, 192);
            txtNombre.Cursor = Cursors.IBeam;
            txtNombre.Location = new Point(8, 32);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(180, 23);
            txtNombre.TabIndex = 2;
            txtNombre.Tag = "TGNombreGU";
            // 
            // txtApellido
            // 
            txtApellido.BackColor = Color.FromArgb(192, 255, 192);
            txtApellido.Cursor = Cursors.IBeam;
            txtApellido.Location = new Point(8, 76);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(180, 23);
            txtApellido.TabIndex = 4;
            txtApellido.Tag = "TGApellidoGU";
            // 
            // lblApellido
            // 
            lblApellido.AutoSize = true;
            lblApellido.Location = new Point(8, 58);
            lblApellido.Name = "lblApellido";
            lblApellido.Size = new Size(51, 15);
            lblApellido.TabIndex = 3;
            lblApellido.Text = "Apellido";
            // 
            // txtGmail
            // 
            txtGmail.BackColor = Color.FromArgb(192, 255, 192);
            txtGmail.Cursor = Cursors.IBeam;
            txtGmail.Location = new Point(8, 164);
            txtGmail.Name = "txtGmail";
            txtGmail.Size = new Size(180, 23);
            txtGmail.TabIndex = 6;
            txtGmail.Tag = "TGGmailGU";
            // 
            // lblGmail
            // 
            lblGmail.AutoSize = true;
            lblGmail.Location = new Point(8, 146);
            lblGmail.Name = "lblGmail";
            lblGmail.Size = new Size(38, 15);
            lblGmail.TabIndex = 5;
            lblGmail.Text = "Gmail";
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.FromArgb(192, 255, 192);
            txtUsuario.Cursor = Cursors.IBeam;
            txtUsuario.Location = new Point(8, 208);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(180, 23);
            txtUsuario.TabIndex = 8;
            txtUsuario.Tag = "TGUsuarioGU";
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Location = new Point(8, 190);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(47, 15);
            lblNombreUsuario.TabIndex = 7;
            lblNombreUsuario.Text = "Usuario";
            // 
            // txtDNI
            // 
            txtDNI.BackColor = Color.FromArgb(192, 255, 192);
            txtDNI.Cursor = Cursors.IBeam;
            txtDNI.Location = new Point(8, 120);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(180, 23);
            txtDNI.TabIndex = 10;
            txtDNI.Tag = "TGDNIGU";
            // 
            // lblDNI
            // 
            lblDNI.AutoSize = true;
            lblDNI.Location = new Point(8, 102);
            lblDNI.Name = "lblDNI";
            lblDNI.Size = new Size(27, 15);
            lblDNI.TabIndex = 9;
            lblDNI.Text = "DNI";
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(8, 234);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(24, 15);
            lblRol.TabIndex = 11;
            lblRol.Text = "Rol";
            // 
            // cbRol
            // 
            cbRol.BackColor = Color.FromArgb(192, 255, 192);
            cbRol.FormattingEnabled = true;
            cbRol.Items.AddRange(new object[] { "Administrador", "Medico" });
            cbRol.Location = new Point(8, 252);
            cbRol.Name = "cbRol";
            cbRol.Size = new Size(180, 23);
            cbRol.TabIndex = 12;
            cbRol.Tag = "TGRolGU";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.BackgroundColor = SystemColors.InactiveCaption;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle16.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle16.BackColor = SystemColors.HotTrack;
            dataGridViewCellStyle16.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle16.ForeColor = Color.White;
            dataGridViewCellStyle16.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle16.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle16.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle16;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Cursor = Cursors.Hand;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.LightSlateGray;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle17.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = Color.LightSlateGray;
            dataGridViewCellStyle17.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle17.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle17.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle17;
            dataGridViewCellStyle18.BackColor = Color.LightSlateGray;
            dataGridViewCellStyle18.Font = new Font("Century Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle18.SelectionBackColor = Color.SteelBlue;
            dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle18;
            dataGridView1.Size = new Size(650, 351);
            dataGridView1.TabIndex = 13;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // btnCrear
            // 
            btnCrear.Anchor = AnchorStyles.None;
            btnCrear.BackColor = Color.SeaGreen;
            btnCrear.Cursor = Cursors.Hand;
            btnCrear.FlatAppearance.BorderColor = Color.Teal;
            btnCrear.FlatAppearance.BorderSize = 20;
            btnCrear.FlatAppearance.CheckedBackColor = Color.Teal;
            btnCrear.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnCrear.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnCrear.Location = new Point(3, 3);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(180, 32);
            btnCrear.TabIndex = 14;
            btnCrear.Text = "Crear";
            btnCrear.UseVisualStyleBackColor = false;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnDesbloquear
            // 
            btnDesbloquear.Anchor = AnchorStyles.None;
            btnDesbloquear.BackColor = Color.SeaGreen;
            btnDesbloquear.Cursor = Cursors.Hand;
            btnDesbloquear.FlatAppearance.BorderColor = Color.Teal;
            btnDesbloquear.FlatAppearance.BorderSize = 20;
            btnDesbloquear.FlatAppearance.CheckedBackColor = Color.Teal;
            btnDesbloquear.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnDesbloquear.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnDesbloquear.Location = new Point(189, 3);
            btnDesbloquear.Name = "btnDesbloquear";
            btnDesbloquear.Size = new Size(180, 32);
            btnDesbloquear.TabIndex = 15;
            btnDesbloquear.Text = "Desbloquear";
            btnDesbloquear.UseVisualStyleBackColor = false;
            btnDesbloquear.Click += btnDesbloquear_Click;
            // 
            // btnModificar
            // 
            btnModificar.Anchor = AnchorStyles.None;
            btnModificar.BackColor = Color.SeaGreen;
            btnModificar.Cursor = Cursors.Hand;
            btnModificar.FlatAppearance.BorderColor = Color.Teal;
            btnModificar.FlatAppearance.BorderSize = 20;
            btnModificar.FlatAppearance.CheckedBackColor = Color.Teal;
            btnModificar.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnModificar.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnModificar.Location = new Point(3, 41);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(180, 32);
            btnModificar.TabIndex = 16;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnActDes
            // 
            btnActDes.Anchor = AnchorStyles.None;
            btnActDes.BackColor = Color.SeaGreen;
            btnActDes.Cursor = Cursors.Hand;
            btnActDes.FlatAppearance.BorderColor = Color.Teal;
            btnActDes.FlatAppearance.BorderSize = 20;
            btnActDes.FlatAppearance.CheckedBackColor = Color.Teal;
            btnActDes.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnActDes.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnActDes.Location = new Point(189, 41);
            btnActDes.Name = "btnActDes";
            btnActDes.Size = new Size(180, 32);
            btnActDes.TabIndex = 17;
            btnActDes.Text = "Desactivar";
            btnActDes.UseVisualStyleBackColor = false;
            btnActDes.Click += btnActDes_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Anchor = AnchorStyles.None;
            btnAplicar.BackColor = Color.SeaGreen;
            btnAplicar.Cursor = Cursors.Hand;
            btnAplicar.FlatAppearance.BorderColor = Color.Teal;
            btnAplicar.FlatAppearance.BorderSize = 20;
            btnAplicar.FlatAppearance.CheckedBackColor = Color.Teal;
            btnAplicar.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnAplicar.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnAplicar.Location = new Point(464, 3);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(180, 32);
            btnAplicar.TabIndex = 18;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = false;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Anchor = AnchorStyles.None;
            btnCancelar.BackColor = Color.SeaGreen;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderColor = Color.Teal;
            btnCancelar.FlatAppearance.BorderSize = 20;
            btnCancelar.FlatAppearance.CheckedBackColor = Color.Teal;
            btnCancelar.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnCancelar.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnCancelar.Location = new Point(464, 41);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(180, 32);
            btnCancelar.TabIndex = 19;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // lblSubtitulo1
            // 
            lblSubtitulo1.Anchor = AnchorStyles.None;
            lblSubtitulo1.AutoSize = true;
            lblSubtitulo1.Location = new Point(312, 74);
            lblSubtitulo1.Name = "lblSubtitulo1";
            lblSubtitulo1.Size = new Size(54, 15);
            lblSubtitulo1.TabIndex = 21;
            lblSubtitulo1.Text = "Mensaje:";
            // 
            // lblModo
            // 
            lblModo.Anchor = AnchorStyles.None;
            lblModo.AutoSize = true;
            lblModo.Location = new Point(372, 74);
            lblModo.Name = "lblModo";
            lblModo.Size = new Size(117, 15);
            lblModo.TabIndex = 22;
            lblModo.Text = "No hay accion activa";
            // 
            // lblSubtitulo2
            // 
            lblSubtitulo2.Anchor = AnchorStyles.None;
            lblSubtitulo2.AutoSize = true;
            lblSubtitulo2.Location = new Point(492, 8);
            lblSubtitulo2.Name = "lblSubtitulo2";
            lblSubtitulo2.Size = new Size(117, 15);
            lblSubtitulo2.TabIndex = 23;
            lblSubtitulo2.Text = "Numero de usuarios:";
            // 
            // lblNumeroUsuarios
            // 
            lblNumeroUsuarios.Anchor = AnchorStyles.None;
            lblNumeroUsuarios.AutoSize = true;
            lblNumeroUsuarios.Location = new Point(615, 8);
            lblNumeroUsuarios.Name = "lblNumeroUsuarios";
            lblNumeroUsuarios.Size = new Size(29, 15);
            lblNumeroUsuarios.TabIndex = 24;
            lblNumeroUsuarios.Text = "N/A";
            // 
            // rdbtnActivos
            // 
            rdbtnActivos.Anchor = AnchorStyles.None;
            rdbtnActivos.AutoSize = true;
            rdbtnActivos.Checked = true;
            rdbtnActivos.Cursor = Cursors.Hand;
            rdbtnActivos.Location = new Point(514, 74);
            rdbtnActivos.Name = "rdbtnActivos";
            rdbtnActivos.Size = new Size(64, 19);
            rdbtnActivos.TabIndex = 25;
            rdbtnActivos.TabStop = true;
            rdbtnActivos.Text = "Activos";
            rdbtnActivos.UseVisualStyleBackColor = true;
            rdbtnActivos.CheckedChanged += rdbtnActivos_CheckedChanged;
            // 
            // rdbtnTodos
            // 
            rdbtnTodos.Anchor = AnchorStyles.None;
            rdbtnTodos.AutoSize = true;
            rdbtnTodos.Cursor = Cursors.Hand;
            rdbtnTodos.Location = new Point(590, 74);
            rdbtnTodos.Name = "rdbtnTodos";
            rdbtnTodos.Size = new Size(57, 19);
            rdbtnTodos.TabIndex = 26;
            rdbtnTodos.Text = "Todos";
            rdbtnTodos.UseVisualStyleBackColor = true;
            rdbtnTodos.CheckedChanged += rdbtnTodos_CheckedChanged;
            // 
            // pnEntradaDatos
            // 
            pnEntradaDatos.BackColor = Color.LightGray;
            pnEntradaDatos.Controls.Add(txtNombre);
            pnEntradaDatos.Controls.Add(lblNombre);
            pnEntradaDatos.Controls.Add(lblApellido);
            pnEntradaDatos.Controls.Add(txtApellido);
            pnEntradaDatos.Controls.Add(lblDNI);
            pnEntradaDatos.Controls.Add(txtDNI);
            pnEntradaDatos.Controls.Add(lblGmail);
            pnEntradaDatos.Controls.Add(txtGmail);
            pnEntradaDatos.Controls.Add(lblNombreUsuario);
            pnEntradaDatos.Controls.Add(txtUsuario);
            pnEntradaDatos.Controls.Add(lblRol);
            pnEntradaDatos.Controls.Add(cbRol);
            pnEntradaDatos.Dock = DockStyle.Right;
            pnEntradaDatos.Location = new Point(650, 0);
            pnEntradaDatos.Name = "pnEntradaDatos";
            pnEntradaDatos.Size = new Size(200, 550);
            pnEntradaDatos.TabIndex = 27;
            // 
            // pnBotones
            // 
            pnBotones.BackColor = Color.LightGray;
            pnBotones.Controls.Add(btnCrear);
            pnBotones.Controls.Add(btnDesbloquear);
            pnBotones.Controls.Add(btnModificar);
            pnBotones.Controls.Add(btnActDes);
            pnBotones.Controls.Add(btnCancelar);
            pnBotones.Controls.Add(btnAplicar);
            pnBotones.Dock = DockStyle.Bottom;
            pnBotones.Location = new Point(0, 450);
            pnBotones.Name = "pnBotones";
            pnBotones.Size = new Size(650, 100);
            pnBotones.TabIndex = 28;
            // 
            // pnTOP
            // 
            pnTOP.Controls.Add(rdbtnTodos);
            pnTOP.Controls.Add(rdbtnActivos);
            pnTOP.Controls.Add(lblModo);
            pnTOP.Controls.Add(lblNumeroUsuarios);
            pnTOP.Controls.Add(lblSubtitulo2);
            pnTOP.Controls.Add(lblSubtitulo1);
            pnTOP.Dock = DockStyle.Top;
            pnTOP.Location = new Point(0, 0);
            pnTOP.Name = "pnTOP";
            pnTOP.Size = new Size(650, 99);
            pnTOP.TabIndex = 29;
            // 
            // pnFILL
            // 
            pnFILL.Controls.Add(dataGridView1);
            pnFILL.Dock = DockStyle.Fill;
            pnFILL.Location = new Point(0, 99);
            pnFILL.Name = "pnFILL";
            pnFILL.Size = new Size(650, 351);
            pnFILL.TabIndex = 30;
            // 
            // FormGestionarUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 550);
            Controls.Add(pnFILL);
            Controls.Add(pnTOP);
            Controls.Add(pnBotones);
            Controls.Add(pnEntradaDatos);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(850, 550);
            Name = "FormGestionarUsuario";
            Text = "GestionarUsuario";
            Load += FormGestionarUsuario_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            pnEntradaDatos.ResumeLayout(false);
            pnEntradaDatos.PerformLayout();
            pnBotones.ResumeLayout(false);
            pnTOP.ResumeLayout(false);
            pnTOP.PerformLayout();
            pnFILL.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Label lblNombre;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private Label lblApellido;
        private TextBox txtGmail;
        private Label lblGmail;
        private TextBox txtUsuario;
        private Label lblNombreUsuario;
        private TextBox txtDNI;
        private Label lblDNI;
        private Label lblRol;
        private ComboBox cbRol;
        private DataGridView dataGridView1;
        private Button btnCrear;
        private Button btnDesbloquear;
        private Button btnModificar;
        private Button btnActDes;
        private Button btnAplicar;
        private Button btnCancelar;
        private Label lblSubtitulo1;
        private Label lblModo;
        private Label lblSubtitulo2;
        private Label lblNumeroUsuarios;
        private RadioButton rdbtnActivos;
        private RadioButton rdbtnTodos;
        private Panel pnEntradaDatos;
        private Panel pnBotones;
        private Panel pnTOP;
        private Panel pnFILL;
    }
}