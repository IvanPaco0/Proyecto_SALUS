namespace View.SubModulos
{
    partial class FormCambiarClave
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
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            lblConfirmarClave = new Label();
            txtClaveConfirmada = new TextBox();
            lblClaveNueva = new Label();
            txtClaveNueva = new TextBox();
            lblClaveActual = new Label();
            txtClaveActual = new TextBox();
            btnAceptar = new Button();
            pbMostrarClave = new PictureBox();
            pbOcultarClave = new PictureBox();
            pbMostrarClaveNueva = new PictureBox();
            pbOcultarClaveNueva = new PictureBox();
            pbMostrarConfirmarClave = new PictureBox();
            pcOcultarConfirmarClave = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbMostrarClave).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbOcultarClave).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbMostrarClaveNueva).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbOcultarClaveNueva).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbMostrarConfirmarClave).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcOcultarConfirmarClave).BeginInit();
            SuspendLayout();
            // 
            // lblConfirmarClave
            // 
            lblConfirmarClave.Anchor = AnchorStyles.None;
            lblConfirmarClave.AutoSize = true;
            lblConfirmarClave.Location = new Point(160, 277);
            lblConfirmarClave.Name = "lblConfirmarClave";
            lblConfirmarClave.Size = new Size(87, 15);
            lblConfirmarClave.TabIndex = 17;
            lblConfirmarClave.Text = "Confimar clave";
            // 
            // txtClaveConfirmada
            // 
            txtClaveConfirmada.Anchor = AnchorStyles.None;
            txtClaveConfirmada.Location = new Point(160, 295);
            txtClaveConfirmada.Name = "txtClaveConfirmada";
            txtClaveConfirmada.Size = new Size(232, 23);
            txtClaveConfirmada.TabIndex = 16;
            txtClaveConfirmada.Tag = "TAGConfirmarclaveCC";
            // 
            // lblClaveNueva
            // 
            lblClaveNueva.Anchor = AnchorStyles.None;
            lblClaveNueva.AutoSize = true;
            lblClaveNueva.Location = new Point(160, 192);
            lblClaveNueva.Name = "lblClaveNueva";
            lblClaveNueva.Size = new Size(71, 15);
            lblClaveNueva.TabIndex = 15;
            lblClaveNueva.Text = "Clave nueva";
            // 
            // txtClaveNueva
            // 
            txtClaveNueva.Anchor = AnchorStyles.None;
            txtClaveNueva.Location = new Point(160, 210);
            txtClaveNueva.Name = "txtClaveNueva";
            txtClaveNueva.Size = new Size(232, 23);
            txtClaveNueva.TabIndex = 14;
            txtClaveNueva.Tag = "TAGClavenuevaCC";
            // 
            // lblClaveActual
            // 
            lblClaveActual.Anchor = AnchorStyles.None;
            lblClaveActual.AutoSize = true;
            lblClaveActual.Location = new Point(160, 107);
            lblClaveActual.Name = "lblClaveActual";
            lblClaveActual.Size = new Size(71, 15);
            lblClaveActual.TabIndex = 13;
            lblClaveActual.Text = "Clave actual";
            // 
            // txtClaveActual
            // 
            txtClaveActual.Anchor = AnchorStyles.None;
            txtClaveActual.Location = new Point(160, 125);
            txtClaveActual.Name = "txtClaveActual";
            txtClaveActual.Size = new Size(232, 23);
            txtClaveActual.TabIndex = 12;
            txtClaveActual.Tag = "TAGClaveactualCC";
            // 
            // btnAceptar
            // 
            btnAceptar.Anchor = AnchorStyles.None;
            btnAceptar.BackColor = Color.SeaGreen;
            btnAceptar.Cursor = Cursors.Hand;
            btnAceptar.Location = new Point(160, 380);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(232, 32);
            btnAceptar.TabIndex = 11;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // pbMostrarClave
            // 
            pbMostrarClave.Anchor = AnchorStyles.None;
            pbMostrarClave.Image = _012IP_View.Properties.Resources.ojo;
            pbMostrarClave.InitialImage = _012IP_View.Properties.Resources.ojo;
            pbMostrarClave.Location = new Point(398, 128);
            pbMostrarClave.Name = "pbMostrarClave";
            pbMostrarClave.Size = new Size(22, 20);
            pbMostrarClave.SizeMode = PictureBoxSizeMode.Zoom;
            pbMostrarClave.TabIndex = 19;
            pbMostrarClave.TabStop = false;
            pbMostrarClave.Click += pbMostrarClave_Click;
            // 
            // pbOcultarClave
            // 
            pbOcultarClave.Anchor = AnchorStyles.None;
            pbOcultarClave.Image = _012IP_View.Properties.Resources.ojos_cruzados;
            pbOcultarClave.Location = new Point(398, 128);
            pbOcultarClave.Name = "pbOcultarClave";
            pbOcultarClave.Size = new Size(22, 20);
            pbOcultarClave.SizeMode = PictureBoxSizeMode.Zoom;
            pbOcultarClave.TabIndex = 18;
            pbOcultarClave.TabStop = false;
            pbOcultarClave.Click += pbOcultarClave_Click;
            // 
            // pbMostrarClaveNueva
            // 
            pbMostrarClaveNueva.Anchor = AnchorStyles.None;
            pbMostrarClaveNueva.Image = _012IP_View.Properties.Resources.ojo;
            pbMostrarClaveNueva.InitialImage = _012IP_View.Properties.Resources.ojo;
            pbMostrarClaveNueva.Location = new Point(398, 213);
            pbMostrarClaveNueva.Name = "pbMostrarClaveNueva";
            pbMostrarClaveNueva.Size = new Size(22, 20);
            pbMostrarClaveNueva.SizeMode = PictureBoxSizeMode.Zoom;
            pbMostrarClaveNueva.TabIndex = 21;
            pbMostrarClaveNueva.TabStop = false;
            pbMostrarClaveNueva.Click += pbMostrarClaveNueva_Click;
            // 
            // pbOcultarClaveNueva
            // 
            pbOcultarClaveNueva.Anchor = AnchorStyles.None;
            pbOcultarClaveNueva.Image = _012IP_View.Properties.Resources.ojos_cruzados;
            pbOcultarClaveNueva.Location = new Point(398, 213);
            pbOcultarClaveNueva.Name = "pbOcultarClaveNueva";
            pbOcultarClaveNueva.Size = new Size(22, 20);
            pbOcultarClaveNueva.SizeMode = PictureBoxSizeMode.Zoom;
            pbOcultarClaveNueva.TabIndex = 20;
            pbOcultarClaveNueva.TabStop = false;
            pbOcultarClaveNueva.Click += pbOcultarClaveNueva_Click;
            // 
            // pbMostrarConfirmarClave
            // 
            pbMostrarConfirmarClave.Anchor = AnchorStyles.None;
            pbMostrarConfirmarClave.Image = _012IP_View.Properties.Resources.ojo;
            pbMostrarConfirmarClave.InitialImage = _012IP_View.Properties.Resources.ojo;
            pbMostrarConfirmarClave.Location = new Point(398, 298);
            pbMostrarConfirmarClave.Name = "pbMostrarConfirmarClave";
            pbMostrarConfirmarClave.Size = new Size(22, 20);
            pbMostrarConfirmarClave.SizeMode = PictureBoxSizeMode.Zoom;
            pbMostrarConfirmarClave.TabIndex = 23;
            pbMostrarConfirmarClave.TabStop = false;
            pbMostrarConfirmarClave.Click += pictureBox1_Click;
            // 
            // pcOcultarConfirmarClave
            // 
            pcOcultarConfirmarClave.Anchor = AnchorStyles.None;
            pcOcultarConfirmarClave.Image = _012IP_View.Properties.Resources.ojos_cruzados;
            pcOcultarConfirmarClave.Location = new Point(398, 298);
            pcOcultarConfirmarClave.Name = "pcOcultarConfirmarClave";
            pcOcultarConfirmarClave.Size = new Size(22, 20);
            pcOcultarConfirmarClave.SizeMode = PictureBoxSizeMode.Zoom;
            pcOcultarConfirmarClave.TabIndex = 22;
            pcOcultarConfirmarClave.TabStop = false;
            pcOcultarConfirmarClave.Click += pictureBox2_Click;
            // 
            // FormCambiarClave
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(552, 519);
            Controls.Add(pbMostrarConfirmarClave);
            Controls.Add(pcOcultarConfirmarClave);
            Controls.Add(pbMostrarClaveNueva);
            Controls.Add(pbOcultarClaveNueva);
            Controls.Add(pbMostrarClave);
            Controls.Add(pbOcultarClave);
            Controls.Add(lblConfirmarClave);
            Controls.Add(txtClaveConfirmada);
            Controls.Add(lblClaveNueva);
            Controls.Add(txtClaveNueva);
            Controls.Add(lblClaveActual);
            Controls.Add(txtClaveActual);
            Controls.Add(btnAceptar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormCambiarClave";
            Text = "CambiarClave";
            Load += FormCambiarClave_Load;
            ((System.ComponentModel.ISupportInitialize)pbMostrarClave).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbOcultarClave).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbMostrarClaveNueva).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbOcultarClaveNueva).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbMostrarConfirmarClave).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcOcultarConfirmarClave).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label lblConfirmarClave;
        private TextBox txtClaveConfirmada;
        private Label lblClaveNueva;
        private TextBox txtClaveNueva;
        private Label lblClaveActual;
        private TextBox txtClaveActual;
        private Button btnAceptar;
        private PictureBox pbMostrarClave;
        private PictureBox pbOcultarClave;
        private PictureBox pbMostrarClaveNueva;
        private PictureBox pbOcultarClaveNueva;
        private PictureBox pbMostrarConfirmarClave;
        private PictureBox pcOcultarConfirmarClave;
    }
}