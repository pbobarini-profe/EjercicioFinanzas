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
    public partial class PRubros : Form
    {

        public PRubros()
        {
            InitializeComponent();
        }
        List<Rubros> rubros = new List<Rubros>();
        Rubros rubroSeleccionado = new Rubros();

        private void PRubros_Load(object sender, EventArgs e)
        {
            rubros = NRubros.Get();
            rubrosBindingSource.DataSource = rubros;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbDescripcion.Text != "" && comboBox1.SelectedIndex >= 0)
                {
                    Rubros r = new Rubros
                    {
                        descripcion = tbDescripcion.Text,
                        tipoRubro = comboBox1.SelectedIndex + 1
                    };

                    NRubros.Create(r);
                    rubros = NRubros.Get();
                    rubrosBindingSource.DataSource = null;
                    rubrosBindingSource.DataSource = rubros;

                    MessageBox.Show("Rubro agregado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    throw new Exception("Complete todos los campos");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_SizeChanged(object sender, EventArgs e)
        {
        }

        private void tbMin_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            {
                try
                {
                    if (tbDescripcion.Text != "" && comboBox1.SelectedIndex >= 0)
                    {
                        rubroSeleccionado.descripcion = tbDescripcion.Text;
                        rubroSeleccionado.tipoRubro = comboBox1.SelectedIndex + 1;
                        NRubros.Update(rubroSeleccionado);

                        Rubros rubro = rubros.Find(r => r.id == rubroSeleccionado.id);
                        rubro.descripcion = rubroSeleccionado.descripcion;
                        rubro.tipoRubro = rubroSeleccionado.tipoRubro;

                        rubrosBindingSource.DataSource = null;
                        rubrosBindingSource.DataSource = rubros;

                        MessageBox.Show("Rubro modificado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        throw new Exception("Complete todos los campos");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            rubroSeleccionado = (Rubros)rubrosBindingSource.Current;
            if (rubroSeleccionado != null)
            {
                tbDescripcion.Text = rubroSeleccionado.descripcion;
                comboBox1.SelectedIndex = rubroSeleccionado.tipoRubro - 1;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (rubroSeleccionado != null)
                {
                    DialogResult result = MessageBox.Show(
                        "¿Desea eliminar el registro?",
                        "Confirmación",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning
                        );
                    if (result == DialogResult.Yes)
                    {
                        NRubros.Delete(rubroSeleccionado.id);
                        rubros.RemoveAll(r => r.id == rubroSeleccionado.id);
                        rubrosBindingSource.DataSource = null;
                        rubrosBindingSource.DataSource = rubros;
                        MessageBox.Show("Rubro eliminado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
        }

        private void button5_Click(object sender, EventArgs e)
        {
            
        }

        private void button6_Click(object sender, EventArgs e)
        {
            PInformeRubros informeRubros = new PInformeRubros(rubros);
            informeRubros.Show();
        }
    }
}
