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

        private void Menu_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'ejercicioFinanzasDataSet.Rubros' table. You can move, or remove it, as needed.
            this.rubrosTableAdapter.Fill(this.ejercicioFinanzasDataSet.Rubros);

        }

        private void pedidosToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void rubrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PRubros pRubros = new PRubros();
            pRubros.Show();
        }

        private void cuentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PCuentas pCuentas = new PCuentas();
            pCuentas.Show();
        }
    }
}
