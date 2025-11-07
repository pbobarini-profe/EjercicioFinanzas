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
    public partial class PInformeCuentas : Form
    {
        public List<DtoInformeCuentas> lista;
        public PInformeCuentas(List<Cuentas> cuentas)
        {
            InitializeComponent();
            lista = cuentas.Select(d => new DtoInformeCuentas
            {
                id = d.id,
                descripcionRubro = d.rubro.descripcion,
                idRubro = d.rubro.id,
                descripcion = d.descripcion,
                rubro = d.rubro
            }).ToList();
        }
        

        private void PInformeCuentas_Load(object sender, EventArgs e)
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
