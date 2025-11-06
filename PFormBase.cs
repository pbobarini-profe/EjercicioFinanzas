using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicioFinanzas
{
    public partial class PFormBase : Form
    {
        public PFormBase()
        {
            InitializeComponent();
        }

        private void PFormBase_Load(object sender, EventArgs e)
        {
            // TODO: esta línea de código carga datos en la tabla 'csharpDataSet.Comprobantes' Puede moverla o quitarla según sea necesario.
            this.comprobantesTableAdapter.Fill(this.csharpDataSet.Comprobantes);

        }
    }
}
