using Microsoft.Reporting.WinForms;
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

namespace EjercicioFinanzas
{
    public partial class PInformeRubros : Form
    {
        public List<Rubros> lista;
        public PInformeRubros(List<Rubros> rubros)
        {
            InitializeComponent();
            lista = rubros;
        }

        private void PInformeRubros_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(
                new ReportDataSource(
                    "DataSet1",
                    lista
                    ));
            this.reportViewer1.RefreshReport();
        }
    }
}
