using Microsoft.Reporting.WinForms;
using Modelos;
using Negocio;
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
    public partial class PReporte : Form
    {
        private int comprobanteId;
        public PReporte(int id)
        {
            InitializeComponent();
            comprobanteId = id;
        }

        private void PReporte_Load(object sender, EventArgs e)
        {
            var comp = NComprobantes.GetAllDto().FirstOrDefault(c => c.Id == comprobanteId);
            if (comp == null)
            {
                MessageBox.Show("No se encontró el comprobante", "Error", MessageBoxButtons.OK);
                return;
            }

            List<DtoReporte> lista = new List<DtoReporte>
            {
                new DtoReporte   //CREO UNA LISTA CON UN SOLO ELEMENTO. VOY A MOSTRAR UN SOLO COMPROBANTE
                {
                    Numero = comp.Numero,
                    Descripcion = comp.Descripcion,
                    Monto = comp.Monto,
                    Fecha = comp.Fecha,
                    TipoComprobante = comp.TipoComprobante
                }
            };
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", lista));
            reportViewer1.RefreshReport();
            this.reportViewer1.RefreshReport();
        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
