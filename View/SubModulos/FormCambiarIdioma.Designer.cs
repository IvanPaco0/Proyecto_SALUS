namespace _012IP_View.SubModulos
{
    partial class FormCambiarIdioma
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
            lblCambiarIdioma = new Label();
            cbIdiomas = new ComboBox();
            btnCambiar = new Button();
            SuspendLayout();
            // 
            // lblCambiarIdioma
            // 
            lblCambiarIdioma.Anchor = AnchorStyles.None;
            lblCambiarIdioma.AutoSize = true;
            lblCambiarIdioma.Location = new Point(167, 102);
            lblCambiarIdioma.Name = "lblCambiarIdioma";
            lblCambiarIdioma.Size = new Size(92, 15);
            lblCambiarIdioma.TabIndex = 0;
            lblCambiarIdioma.Text = "Cambiar Idioma";
            // 
            // cbIdiomas
            // 
            cbIdiomas.Anchor = AnchorStyles.None;
            cbIdiomas.BackColor = Color.FromArgb(192, 255, 192);
            cbIdiomas.FormattingEnabled = true;
            cbIdiomas.Items.AddRange(new object[] { "Español", "Ingles", "Chino" });
            cbIdiomas.Location = new Point(123, 120);
            cbIdiomas.Name = "cbIdiomas";
            cbIdiomas.Size = new Size(180, 23);
            cbIdiomas.TabIndex = 13;
            cbIdiomas.Tag = "Rol";
            // 
            // btnCambiar
            // 
            btnCambiar.Anchor = AnchorStyles.None;
            btnCambiar.BackColor = Color.SeaGreen;
            btnCambiar.Cursor = Cursors.Hand;
            btnCambiar.FlatAppearance.BorderColor = Color.Teal;
            btnCambiar.FlatAppearance.BorderSize = 20;
            btnCambiar.FlatAppearance.CheckedBackColor = Color.Teal;
            btnCambiar.FlatAppearance.MouseDownBackColor = Color.Teal;
            btnCambiar.FlatAppearance.MouseOverBackColor = Color.Teal;
            btnCambiar.Location = new Point(123, 149);
            btnCambiar.Name = "btnCambiar";
            btnCambiar.Size = new Size(180, 32);
            btnCambiar.TabIndex = 21;
            btnCambiar.Text = "Cambiar";
            btnCambiar.UseVisualStyleBackColor = false;
            btnCambiar.Click += btnCambiar_Click;
            // 
            // FormCambiarIdioma
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(427, 282);
            Controls.Add(btnCambiar);
            Controls.Add(cbIdiomas);
            Controls.Add(lblCambiarIdioma);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormCambiarIdioma";
            Text = "FormCambiarIdioma";
            Load += FormCambiarIdioma_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCambiarIdioma;
        private ComboBox cbIdiomas;
        private Button btnCambiar;
    }
}