using EjercicioFinanzas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicioClinica
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void asientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PAsientos form1 = new PAsientos();
            form1.Show();

        }
        private void tiposAsientosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PTiposAsientos form2 = new PTiposAsientos();
            form2.Show();
        }
    }
}
