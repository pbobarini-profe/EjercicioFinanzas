using Microsoft.Reporting.WinForms;
using Modelos;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace EjercicioFinanzas
{
    public partial class PReporte : Form
    {
        public PReporte()
        {
            InitializeComponent();
            Load += PReporte_Load;
        }

        private void PReporte_Load(object sender, EventArgs e)
        {
            try
            {
                var detalles = NMovimientos.GetListado();

                List<DtoInforme> lista = detalles.Select(d => new DtoInforme
                {
                    id = d.id,
                    cuenta = d.cuenta,
                    asiento = d.asiento,
                    debeHaber = d.debeHaber,
                    monto = d.monto
                }).ToList();

                reportViewer1.Reset();
                reportViewer1.ProcessingMode = ProcessingMode.Local;
                reportViewer1.LocalReport.DataSources.Clear();

                reportViewer1.LocalReport.DataSources.Add(
                    new ReportDataSource("DataSet1", lista)
                );

                reportViewer1.LocalReport.ReportEmbeddedResource = "EjercicioFinanzas.Report1.rdlc";

                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar el reporte: " + ex.Message,
                    "Reporte", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
