namespace pryLogin_c__poo_forms
{
    partial class frmPrincipal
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
            pcbMenu = new PictureBox();
            pcbAlumnos = new PictureBox();
            pcbCarrera = new PictureBox();
            pcbDocentes = new PictureBox();
            pcbUsuarios = new PictureBox();
            pcbTitulo = new PictureBox();
            pnlContenedor = new Panel();
            pcbSalir = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pcbMenu).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbAlumnos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbCarrera).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbDocentes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbUsuarios).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbTitulo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pcbSalir).BeginInit();
            SuspendLayout();
            // 
            // pcbMenu
            // 
            pcbMenu.BorderStyle = BorderStyle.FixedSingle;
            pcbMenu.Image = Properties.Resources.menu;
            pcbMenu.Location = new Point(12, 12);
            pcbMenu.Name = "pcbMenu";
            pcbMenu.Size = new Size(586, 985);
            pcbMenu.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbMenu.TabIndex = 0;
            pcbMenu.TabStop = false;
            // 
            // pcbAlumnos
            // 
            pcbAlumnos.BorderStyle = BorderStyle.FixedSingle;
            pcbAlumnos.Image = Properties.Resources.Alumnos1;
            pcbAlumnos.Location = new Point(124, 177);
            pcbAlumnos.Name = "pcbAlumnos";
            pcbAlumnos.Size = new Size(372, 139);
            pcbAlumnos.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbAlumnos.TabIndex = 1;
            pcbAlumnos.TabStop = false;
            pcbAlumnos.MouseDown += pcbGeneral_MouseDown;
            pcbAlumnos.MouseUp += pcbGeneral_MouseUp;
            // 
            // pcbCarrera
            // 
            pcbCarrera.BorderStyle = BorderStyle.FixedSingle;
            pcbCarrera.Image = Properties.Resources.carreras1;
            pcbCarrera.Location = new Point(124, 322);
            pcbCarrera.Name = "pcbCarrera";
            pcbCarrera.Size = new Size(372, 139);
            pcbCarrera.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbCarrera.TabIndex = 2;
            pcbCarrera.TabStop = false;
            pcbCarrera.MouseDown += pcbGeneral_MouseDown;
            pcbCarrera.MouseUp += pcbGeneral_MouseUp;
            // 
            // pcbDocentes
            // 
            pcbDocentes.BorderStyle = BorderStyle.FixedSingle;
            pcbDocentes.Image = Properties.Resources.docentepng1;
            pcbDocentes.Location = new Point(124, 467);
            pcbDocentes.Name = "pcbDocentes";
            pcbDocentes.Size = new Size(372, 139);
            pcbDocentes.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbDocentes.TabIndex = 3;
            pcbDocentes.TabStop = false;
            pcbDocentes.MouseDown += pcbGeneral_MouseDown;
            pcbDocentes.MouseUp += pcbGeneral_MouseUp;
            // 
            // pcbUsuarios
            // 
            pcbUsuarios.BorderStyle = BorderStyle.FixedSingle;
            pcbUsuarios.Image = Properties.Resources.Usuarios1;
            pcbUsuarios.Location = new Point(124, 612);
            pcbUsuarios.Name = "pcbUsuarios";
            pcbUsuarios.Size = new Size(372, 139);
            pcbUsuarios.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbUsuarios.TabIndex = 4;
            pcbUsuarios.TabStop = false;
            pcbUsuarios.MouseDown += pcbGeneral_MouseDown;
            pcbUsuarios.MouseUp += pcbGeneral_MouseUp;
            // 
            // pcbTitulo
            // 
            pcbTitulo.BorderStyle = BorderStyle.FixedSingle;
            pcbTitulo.Image = Properties.Resources.sistemaescolarbaner;
            pcbTitulo.Location = new Point(621, 12);
            pcbTitulo.Name = "pcbTitulo";
            pcbTitulo.Size = new Size(1287, 205);
            pcbTitulo.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbTitulo.TabIndex = 5;
            pcbTitulo.TabStop = false;
            // 
            // pnlContenedor
            // 
            pnlContenedor.BackColor = Color.White;
            pnlContenedor.BorderStyle = BorderStyle.FixedSingle;
            pnlContenedor.Location = new Point(621, 244);
            pnlContenedor.Name = "pnlContenedor";
            pnlContenedor.Size = new Size(1287, 753);
            pnlContenedor.TabIndex = 6;
            // 
            // pcbSalir
            // 
            pcbSalir.BorderStyle = BorderStyle.FixedSingle;
            pcbSalir.Image = Properties.Resources.salir;
            pcbSalir.Location = new Point(124, 757);
            pcbSalir.Name = "pcbSalir";
            pcbSalir.Size = new Size(372, 139);
            pcbSalir.SizeMode = PictureBoxSizeMode.StretchImage;
            pcbSalir.TabIndex = 7;
            pcbSalir.TabStop = false;
            pcbSalir.Click += pcbSalir_Click;
            pcbSalir.MouseDown += pcbGeneral_MouseDown;
            pcbSalir.MouseUp += pcbGeneral_MouseUp;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(56, 87, 35);
            ClientSize = new Size(1920, 1009);
            Controls.Add(pcbSalir);
            Controls.Add(pnlContenedor);
            Controls.Add(pcbTitulo);
            Controls.Add(pcbUsuarios);
            Controls.Add(pcbDocentes);
            Controls.Add(pcbCarrera);
            Controls.Add(pcbAlumnos);
            Controls.Add(pcbMenu);
            Name = "frmPrincipal";
            Text = "Sistema Escolar";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pcbMenu).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbAlumnos).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbCarrera).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbDocentes).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbUsuarios).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbTitulo).EndInit();
            ((System.ComponentModel.ISupportInitialize)pcbSalir).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pcbMenu;
        private PictureBox pcbAlumnos;
        private PictureBox pcbCarrera;
        private PictureBox pcbDocentes;
        private PictureBox pcbUsuarios;
        private PictureBox pcbTitulo;
        private Panel pnlContenedor;
        private PictureBox pcbSalir;
    }
}