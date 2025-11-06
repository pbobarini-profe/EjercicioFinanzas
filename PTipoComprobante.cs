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
    public partial class PTipoComprobante : Form
    {
        List<TipoComprobantes> listaTipos = new List<TipoComprobantes>();
        TipoComprobantes tipoSeleccionado = new TipoComprobantes();
        public PTipoComprobante()
        {
            InitializeComponent();
        }
        public void UpdateGrid()// MÉTODO PARA ACTUALIZAR EL DATAGRID EN TIEMPO REAL (MANERA MENOS EFICIENTE)
        {
            listaTipos = NTipoComprobante.Get();
            tipoComprobantesBindingSource.DataSource = null;
            tipoComprobantesBindingSource.DataSource = listaTipos;
        }

        private void PTipoComprobante_Load(object sender, EventArgs e)
        {
            listaTipos = NTipoComprobante.Get();
            tipoComprobantesBindingSource.DataSource = listaTipos;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            tipoSeleccionado = (TipoComprobantes)tipoComprobantesBindingSource.Current;
            if (tipoSeleccionado != null)
            {
                txtDescripcion.Text = tipoSeleccionado.descripcion;
                labelId.Text = ("ID: " + tipoSeleccionado.id.ToString()); //ERROR: ESTABA INTENTANDO PARSEAR 2 VECES UN INT.
                //CUANDO EN REALIDAD DEBÍA PASARLO A STRING (To.String())
            }
            else MessageBox.Show("No seleccionaste nada");
        }

        //--------------------BOTONES--------------------
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                //VALIDACIÓN
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MessageBox.Show("El campo está vacío", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                string descripcion = txtDescripcion.Text;
                TipoComprobantes tipo = new TipoComprobantes { descripcion = descripcion };
                NTipoComprobante.Create(tipo);
                listaTipos.Add(tipo);
                txtDescripcion.Clear();
                UpdateGrid();
                MessageBox.Show("Registrado con éxito", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information); //MESSAGE BOX PERSONALIZADO
                
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MessageBox.Show("El campo está vacío", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                DialogResult result = MessageBox.Show("Desea borrar el registro?", "Confirmacion eliminar", MessageBoxButtons.YesNo,MessageBoxIcon.Hand);
                if (result == DialogResult.Yes)
                {
                    NTipoComprobante.Delete(tipoSeleccionado);
                    MessageBox.Show("¡Registro eliminado con muchisimo éxito!", "Exito", MessageBoxButtons.OK);
                    UpdateGrid();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MessageBox.Show("El campo está vacío", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    return;
                }
                DialogResult result = MessageBox.Show("Desea modificar el registro?", "Confirmacion modificar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    tipoSeleccionado.descripcion = txtDescripcion.Text.Trim(); //ACTUALIZO EL OBJETO ANTES DE MANDARLO A NEGOCIO. CON TRIM ELIMINO LOS ESPACIOS EN BLANCO
                    NTipoComprobante.Update(tipoSeleccionado);
                    MessageBox.Show("¡Registro modificado con exito!", "Exito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    UpdateGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtDescripcion.Clear();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
