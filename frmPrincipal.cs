using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryLogin_c__poo_forms
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void pcbSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void pcbGeneral_MouseDown(object miPictureSeleccionado, MouseEventArgs e)
        {
            PictureBox pcb = (PictureBox)miPictureSeleccionado;
            pcb.Location = new Point(pcb.Location.X + 3, pcb.Location.Y + 3);
        }
        private void pcbGeneral_MouseUp(object miPictureSeleccionado, MouseEventArgs e)
        {
            PictureBox pcb = (PictureBox)miPictureSeleccionado;
            pcb.Location = new Point(pcb.Location.X - 3, pcb.Location.Y - 3);
        }
    }
}
