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
    public partial class PFormulario2 : Form
    {
        public PFormulario2()
        {
            InitializeComponent();
            Load += PFormulario2_Load;
        }

        private void PFormulario2_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            dgv.Columns.Clear();
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                DataPropertyName = "id",
                HeaderText = "Id",
                Width = 60
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCuenta",
                DataPropertyName = "cuenta",
                HeaderText = "Cuenta",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAsiento",
                DataPropertyName = "asiento",
                HeaderText = "Asiento",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMonto",
                DataPropertyName = "monto",
                HeaderText = "Monto",
                Width = 100
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDH",
                DataPropertyName = "debeHaber",
                HeaderText = "D/H (1/2)",
                Width = 90
            });
        }

        private void CargarDatos()
        {
            dgv.DataSource = NMovimientos.GetListado();
            dgv.ClearSelection();
        }
    }
}
