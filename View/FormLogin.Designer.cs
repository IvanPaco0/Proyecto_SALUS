
namespace View
{
    partial class FormLogin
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
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            pbMostrarClave = new PictureBox();
            pbOcultarClave = new PictureBox();
            lblContrasena = new Label();
            lblUsuario = new Label();
            btnSalir = new Button();
            lblMensageError = new Label();
            btnAcceder = new Button();
            txtbContraseña = new TextBox();
            txtbUsuario = new TextBox();
            lblInicioDeSesion = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbMostrarClave).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbOcultarClave).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(207, 500);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.SeaGreen;
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = _012IP_View.Properties.Resources._10dc7b1c_a4a7_4b73_a635_29e7bfec_Photoroom;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(207, 500);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(pbMostrarClave);
            panel2.Controls.Add(pbOcultarClave);
            panel2.Controls.Add(lblContrasena);
            panel2.Controls.Add(lblUsuario);
            panel2.Controls.Add(btnSalir);
            panel2.Controls.Add(lblMensageError);
            panel2.Controls.Add(btnAcceder);
            panel2.Controls.Add(txtbContraseña);
            panel2.Controls.Add(txtbUsuario);
            panel2.Controls.Add(lblInicioDeSesion);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(207, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(593, 500);
            panel2.TabIndex = 1;
            // 
            // pbMostrarClave
            // 
            pbMostrarClave.Anchor = AnchorStyles.None;
            pbMostrarClave.Image = _012IP_View.Properties.Resources.ojo;
            pbMostrarClave.InitialImage = _012IP_View.Properties.Resources.ojo;
            pbMostrarClave.Location = new Point(416, 265);
            pbMostrarClave.Name = "pbMostrarClave";
            pbMostrarClave.Size = new Size(22, 20);
            pbMostrarClave.SizeMode = PictureBoxSizeMode.Zoom;
            pbMostrarClave.TabIndex = 9;
            pbMostrarClave.TabStop = false;
            pbMostrarClave.Click += pictureBox3_Click;
            // 
            // pbOcultarClave
            // 
            pbOcultarClave.Anchor = AnchorStyles.None;
            pbOcultarClave.Image = _012IP_View.Properties.Resources.ojos_cruzados;
            pbOcultarClave.Location = new Point(416, 265);
            pbOcultarClave.Name = "pbOcultarClave";
            pbOcultarClave.Size = new Size(22, 20);
            pbOcultarClave.SizeMode = PictureBoxSizeMode.Zoom;
            pbOcultarClave.TabIndex = 8;
            pbOcultarClave.TabStop = false;
            pbOcultarClave.Click += pbOcultarClave_Click;
            // 
            // lblContrasena
            // 
            lblContrasena.Anchor = AnchorStyles.None;
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(105, 265);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(67, 15);
            lblContrasena.TabIndex = 7;
            lblContrasena.Text = "Contraseña";
            lblContrasena.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblUsuario
            // 
            lblUsuario.Anchor = AnchorStyles.None;
            lblUsuario.AutoSize = true;
            lblUsuario.ImageAlign = ContentAlignment.TopLeft;
            lblUsuario.Location = new Point(105, 238);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(47, 15);
            lblUsuario.TabIndex = 6;
            lblUsuario.Text = "Usuario";
            lblUsuario.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnSalir
            // 
            btnSalir.Anchor = AnchorStyles.None;
            btnSalir.BackColor = Color.SeaGreen;
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.Location = new Point(178, 347);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(232, 32);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // lblMensageError
            // 
            lblMensageError.Anchor = AnchorStyles.None;
            lblMensageError.AutoSize = true;
            lblMensageError.Location = new Point(178, 289);
            lblMensageError.Name = "lblMensageError";
            lblMensageError.Size = new Size(95, 15);
            lblMensageError.TabIndex = 4;
            lblMensageError.Text = "Mensaje de error";
            lblMensageError.Visible = false;
            // 
            // btnAcceder
            // 
            btnAcceder.Anchor = AnchorStyles.None;
            btnAcceder.BackColor = Color.SeaGreen;
            btnAcceder.Cursor = Cursors.Hand;
            btnAcceder.Location = new Point(178, 309);
            btnAcceder.Name = "btnAcceder";
            btnAcceder.Size = new Size(232, 32);
            btnAcceder.TabIndex = 3;
            btnAcceder.Text = "Acceder";
            btnAcceder.UseVisualStyleBackColor = false;
            btnAcceder.Click += btnLogin_Click;
            // 
            // txtbContraseña
            // 
            txtbContraseña.Anchor = AnchorStyles.None;
            txtbContraseña.BackColor = SystemColors.InactiveBorder;
            txtbContraseña.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtbContraseña.Location = new Point(178, 259);
            txtbContraseña.Name = "txtbContraseña";
            txtbContraseña.Size = new Size(232, 26);
            txtbContraseña.TabIndex = 2;
            txtbContraseña.Tag = "TGContrasenaL";
            // 
            // txtbUsuario
            // 
            txtbUsuario.Anchor = AnchorStyles.None;
            txtbUsuario.BackColor = SystemColors.InactiveBorder;
            txtbUsuario.Cursor = Cursors.IBeam;
            txtbUsuario.Font = new Font("Arial", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtbUsuario.Location = new Point(178, 227);
            txtbUsuario.Name = "txtbUsuario";
            txtbUsuario.Size = new Size(232, 26);
            txtbUsuario.TabIndex = 1;
            txtbUsuario.Tag = "TGUsuarioL";
            // 
            // lblInicioDeSesion
            // 
            lblInicioDeSesion.Anchor = AnchorStyles.None;
            lblInicioDeSesion.Font = new Font("Arial Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInicioDeSesion.Location = new Point(170, 151);
            lblInicioDeSesion.Name = "lblInicioDeSesion";
            lblInicioDeSesion.Size = new Size(265, 44);
            lblInicioDeSesion.TabIndex = 0;
            lblInicioDeSesion.Text = "Inicio de sesion";
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 500);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(800, 500);
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormLogin";
            Load += FormLogin_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbMostrarClave).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbOcultarClave).EndInit();
            ResumeLayout(false);
        }



        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label lblInicioDeSesion;
        private TextBox txtbUsuario;
        private Button btnAcceder;
        private TextBox txtbContraseña;
        private Label lblMensageError;
        private Button btnSalir;
        private Label lblContrasena;
        private Label lblUsuario;
        private PictureBox pbOcultarClave;
        private PictureBox pbMostrarClave;
    }
}