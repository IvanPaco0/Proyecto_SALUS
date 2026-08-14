namespace _012IP_View.SubModulos
{
    partial class FormInicio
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
            ContenedorPrincipal = new Panel();
            pictureBox1 = new PictureBox();
            ContenedorPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // ContenedorPrincipal
            // 
            ContenedorPrincipal.Controls.Add(pictureBox1);
            ContenedorPrincipal.Dock = DockStyle.Fill;
            ContenedorPrincipal.Location = new Point(0, 0);
            ContenedorPrincipal.Name = "ContenedorPrincipal";
            ContenedorPrincipal.Size = new Size(800, 450);
            ContenedorPrincipal.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = Properties.Resources._10dc7b1c_a4a7_4b73_a635_29e7bfec_Photoroom;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(800, 450);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // FormInicio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(ContenedorPrincipal);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormInicio";
            Text = "FormInicio";
            Load += FormInicio_Load;
            ContenedorPrincipal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel ContenedorPrincipal;
        private PictureBox pictureBox1;
    }
}