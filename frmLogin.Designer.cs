namespace pryLogin_c__poo_forms
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pcbLogin2 = new PictureBox();
            txtUsuario = new TextBox();
            txtPassword = new TextBox();
            pcbLogin = new PictureBox();
            btnAcceder = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)pcbLogin2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbLogin).BeginInit();
            SuspendLayout();
            // 
            // pcbLogin2
            // 
            pcbLogin2.Image = Properties.Resources.Login_PNG_HD_Image;
            pcbLogin2.Location = new Point(12, 29);
            pcbLogin2.Name = "pcbLogin2";
            pcbLogin2.Size = new Size(176, 185);
            pcbLogin2.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbLogin2.TabIndex = 0;
            pcbLogin2.TabStop = false;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = SystemColors.InactiveCaption;
            txtUsuario.Font = new Font("Verdana", 14.25F);
            txtUsuario.Location = new Point(213, 28);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.PlaceholderText = "Usuario";
            txtUsuario.Size = new Size(242, 31);
            txtUsuario.TabIndex = 1;
            txtUsuario.UseSystemPasswordChar = true;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = SystemColors.InactiveCaption;
            txtPassword.Font = new Font("Verdana", 14.25F);
            txtPassword.Location = new Point(213, 79);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Contraseña";
            txtPassword.Size = new Size(242, 31);
            txtPassword.TabIndex = 2;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // pcbLogin
            // 
            pcbLogin.Image = Properties.Resources.UsuarioLogin;
            pcbLogin.Location = new Point(484, 28);
            pcbLogin.Name = "pcbLogin";
            pcbLogin.Size = new Size(126, 129);
            pcbLogin.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbLogin.TabIndex = 3;
            pcbLogin.TabStop = false;
            // 
            // btnAcceder
            // 
            btnAcceder.BackColor = Color.SteelBlue;
            btnAcceder.Font = new Font("Verdana", 14.25F, FontStyle.Bold);
            btnAcceder.Location = new Point(213, 138);
            btnAcceder.Name = "btnAcceder";
            btnAcceder.Size = new Size(107, 47);
            btnAcceder.TabIndex = 5;
            btnAcceder.Text = "Acceder";
            btnAcceder.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.SteelBlue;
            btnSalir.Font = new Font("Verdana", 14.25F, FontStyle.Bold);
            btnSalir.Location = new Point(348, 138);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(107, 47);
            btnSalir.TabIndex = 6;
            btnSalir.Text = "Salida";
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(679, 238);
            Controls.Add(btnSalir);
            Controls.Add(btnAcceder);
            Controls.Add(pcbLogin);
            Controls.Add(txtPassword);
            Controls.Add(txtUsuario);
            Controls.Add(pcbLogin2);
            Name = "frmLogin";
            Text = "Control de acceso";
            ((System.ComponentModel.ISupportInitialize)pcbLogin2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbLogin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pcbLogin2;
        private TextBox txtUsuario;
        private TextBox txtPassword;
        private PictureBox pcbLogin;
        private Button btnAcceder;
        private Button btnSalir;
    }
}
