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
    public partial class PReporteAsientos : Form
    {
        public List<DatosInforme> ListaParaReporte { get; set; }
        public PReporteAsientos()
        {
            InitializeComponent();
        }

        private void PReporteAsientos_Load(object sender, EventArgs e)
        {
            try
            {
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportEmbeddedResource = "EjercicioFinanzas.Report1.rdlc";
                ReportDataSource rds = new ReportDataSource("DSAsientos", ListaParaReporte);
                reportViewer1.LocalReport.DataSources.Add(rds);
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el reporte: {ex.Message}");
            }
        }
    }
}
