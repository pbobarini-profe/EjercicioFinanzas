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
    public partial class PTiposAsientos : Form
    {
        List<TiposAsientos> listaTipos = new List<TiposAsientos>();
        TiposAsientos tipoSeleccionado = new TiposAsientos();
        public PTiposAsientos()
        {
            InitializeComponent();
        }

        private void PTiposAsientos_Load(object sender, EventArgs e)
        {
            listaTipos = NTiposAsientos.GetAll();
            tiposAsientosBindingSource.DataSource = listaTipos;
            dataGridView1.DataSource = tiposAsientosBindingSource;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            tipoSeleccionado = (TiposAsientos)tiposAsientosBindingSource.Current;
            if (tipoSeleccionado != null)
            {
                textBox1.Text = tipoSeleccionado.id.ToString();
                textBox2.Text = tipoSeleccionado.descripcion;
            }
        }
        private void LimpiarCampos()
        {
            textBox1.Text = "";
            textBox2.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                TiposAsientos nuevoTipo = new TiposAsientos();
                nuevoTipo.descripcion =  textBox2.Text;
                NTiposAsientos.Create(nuevoTipo);              
                MessageBox.Show("Tipo de asiento agregado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                listaTipos = NTiposAsientos.GetAll();
                tiposAsientosBindingSource.DataSource = null;
                tiposAsientosBindingSource.DataSource = listaTipos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Está seguro de eliminar este Tipo de Asiento?", "Confirmar Baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int.TryParse(textBox1.Text, out int idBorrar);
                    NTiposAsientos.Delete(idBorrar);
                    MessageBox.Show("Tipo de Asiento eliminado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimpiarCampos();
                    listaTipos = NTiposAsientos.GetAll();
                    tiposAsientosBindingSource.DataSource = null;
                    tiposAsientosBindingSource.DataSource = listaTipos;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text) || textBox1.Text == "0")
                {
                    MessageBox.Show("Debe seleccionar un Tipo de Asiento de la lista para modificar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                tipoSeleccionado.id = int.Parse(textBox1.Text);
                tipoSeleccionado.descripcion = textBox2.Text;
                NTiposAsientos.Update(tipoSeleccionado);
                MessageBox.Show("Tipo de Asiento modificado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarCampos();
                listaTipos = NTiposAsientos.GetAll();
                tiposAsientosBindingSource.DataSource = null;
                tiposAsientosBindingSource.DataSource = listaTipos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            List<TiposAsientos> datosDelReporte = listaTipos;
            if (datosDelReporte == null || datosDelReporte.Count == 0)
            {
                MessageBox.Show("No hay datos para mostrar en el reporte.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            PReporteTiposAsientos visor = new PReporteTiposAsientos();
            visor.ListaParaReporte = datosDelReporte;
            visor.Show();
        }
    }
}
