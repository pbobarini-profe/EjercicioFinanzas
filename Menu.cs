using EjercicioFinanzas;
using Modelos;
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
        TipoComprobantes tipoSeleccionado = new TipoComprobantes();
        public Menu()
        {
            InitializeComponent();
        }

        private void btnTipoComprobante_Click(object sender, EventArgs e)
        {
            PTipoComprobante pTipoComprobante = new PTipoComprobante();
            pTipoComprobante.Show();
        }

        private void btnComprobante_Click(object sender, EventArgs e)
        {
            PComprobantes pComprobante = new PComprobantes();
            pComprobante.Show();
        }
    }
}
