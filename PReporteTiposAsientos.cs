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
    public partial class PReporteTiposAsientos : Form
    {
        public List<TiposAsientos> ListaParaReporte { get; set; }
        public PReporteTiposAsientos()
        {
            InitializeComponent();
        }

        private void PReporteTiposAsientos_Load(object sender, EventArgs e)
        {
            try
            {
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.ReportEmbeddedResource = "EjercicioFinanzas.Report2.rdlc";
                ReportDataSource rds = new ReportDataSource("DSTiposAsientos", ListaParaReporte);

                reportViewer1.LocalReport.DataSources.Add(rds);
                this.reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el reporte: {ex.Message}");
            }
            
        }


    }
}
