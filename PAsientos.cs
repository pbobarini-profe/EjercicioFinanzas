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
    public partial class PAsientos : Form
    {
        List<Asientos> asientos = new List<Asientos>();
        Asientos asientoSeleccionar = new Asientos();
        public PAsientos()
        {
            InitializeComponent();
            this.Load += new EventHandler(PAsientos_Load);
        }
        private void button1_Click(object sender, EventArgs e)
        {
                try
                {
                    Asientos nuevoAsiento = new Asientos();
                    nuevoAsiento.fecha = dtpFecha.Value;
                    nuevoAsiento.descripcion = tbDescripcion.Text;
                    nuevoAsiento.tipoAsiento = (TiposAsientos)cbTipoAsiento.SelectedItem;
                    NAsientos.Create(nuevoAsiento);
                    MessageBox.Show("Asiento agregado con exito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    asientos = NAsientos.GetAll();
                    asientosBindingSource.DataSource = null;
                    asientosBindingSource.DataSource = asientos;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error:{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
        }

        private void LimpiarCampos()
        {
            tbId.Text = "";
            dtpFecha.Value = DateTime.Now;
            tbDescripcion.Clear();
            cbTipoAsiento.SelectedIndex = -1;
        }

        private void PAsientos_Load(object sender, EventArgs e)
        {
            cbTipoAsiento.DataSource = NTiposAsientos.GetAll();
            cbTipoAsiento.DisplayMember = "descripcion";
            cbTipoAsiento.ValueMember = "id";
            asientos = NAsientos.GetAll();
            asientosBindingSource.DataSource = asientos;
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("¿Eliminar asiento seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) 
                {
                    int.TryParse(tbId.Text, out int idBorrar);                   
                    NAsientos.Delete(idBorrar);                 
                    MessageBox.Show("Eliminado correctamente.");
                    LimpiarCampos();
                    asientos = NAsientos.GetAll();
                    asientosBindingSource.DataSource = null;
                    asientosBindingSource.DataSource = asientos;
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
                if (string.IsNullOrWhiteSpace(tbId.Text) || tbId.Text == "0")
                {
                    MessageBox.Show("Debe seleccionar un asiento para modificar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                asientoSeleccionar.id = int.Parse(tbId.Text);
                asientoSeleccionar.fecha = dtpFecha.Value;
                asientoSeleccionar.descripcion = tbDescripcion.Text;
                asientoSeleccionar.tipoAsiento = (TiposAsientos)cbTipoAsiento.SelectedItem;
                NAsientos.Update(asientoSeleccionar);
                MessageBox.Show("Asiento modificado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                asientos = NAsientos.GetAll();
                asientosBindingSource.DataSource = null;
                asientosBindingSource.DataSource = asientos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        private void button6_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            asientoSeleccionar = (Asientos)asientosBindingSource.Current;

           
            if (asientoSeleccionar != null)
            {
                tbId.Text = asientoSeleccionar.id.ToString();
                dtpFecha.Value = asientoSeleccionar.fecha;
                tbDescripcion.Text = asientoSeleccionar.descripcion;
                cbTipoAsiento.SelectedValue = asientoSeleccionar.tipoAsiento.id;
            }
        
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            string textoFiltro = textBox3.Text.ToLower();

            if (string.IsNullOrWhiteSpace(textoFiltro))
            {
                asientosBindingSource.DataSource = asientos;
                return;
            }
            List<Asientos> listaFiltrada = asientos
                .Where(a => a.descripcion.ToLower().Contains(textoFiltro))
                .ToList();

            asientosBindingSource.DataSource = listaFiltrada;
        }

        private void btnDesfiltrar_Click(object sender, EventArgs e)
        {
          
            textBox3.Clear();  
            asientosBindingSource.DataSource = asientos;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            List<Asientos> listaCompleja = (List<Asientos>)asientosBindingSource.DataSource;

            if (listaCompleja == null || listaCompleja.Count == 0)
            {
                MessageBox.Show("No hay datos para mostrar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<Modelos.DatosInforme> listaPlana = listaCompleja.Select(a => new Modelos.DatosInforme
            {
                id = a.id,
                fecha = a.fecha,
                descripcion = a.descripcion,
                tipoAsiento = (a.tipoAsiento == null) ? "N/A" : a.tipoAsiento.descripcion

            }).ToList();

            PReporteAsientos visor = new PReporteAsientos();
            visor.ListaParaReporte = listaPlana; 
            visor.Show();
        }
    }
}
