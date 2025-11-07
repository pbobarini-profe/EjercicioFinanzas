using Microsoft.ReportingServices.RdlExpressions.ExpressionHostObjectModel;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EjercicioFinanzas
{
    public partial class PCuentas : Form
    {
        List<Cuentas> cuentas = new List<Cuentas>();
        List<Rubros> rubros = new List<Rubros>();
        Cuentas cuentaSeleccionada = new Cuentas();
        public PCuentas()
        {
            InitializeComponent();
        }

        private void PCuentas_Load(object sender, EventArgs e)
        {
            rubros = NRubros.Get();
            cbRubro.DataSource = rubros;
            cbRubro.DisplayMember = "descripcion";
            cbRubro.ValueMember = "id";

            cbFiltroTipo.DataSource = rubros;
            cbFiltroTipo.DisplayMember = "descripcion";
            cbFiltroTipo.ValueMember = "id";

            cuentas = NCuentas.Get();
            cuentasBindingSource.DataSource = cuentas;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (tbDescripcion.Text != "")
                {
                    Rubros rubroSeleccionado = (Rubros)cbRubro.SelectedItem;

                    Cuentas c = new Cuentas
                    {
                        descripcion = tbDescripcion.Text,
                        rubro = rubroSeleccionado
                    };

                    NCuentas.Create(c);

                    cuentas = NCuentas.Get(); // actualizo lista

                    cuentasBindingSource.DataSource = null;
                    cuentasBindingSource.DataSource = cuentas;

                    MessageBox.Show("Cuenta agregada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tbDescripcion.Clear();
                    cbRubro.SelectedIndex = 0;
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

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (cuentaSeleccionada != null)
                {
                    DialogResult result = MessageBox.Show("¿Desea eliminar esta cuenta?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        NCuentas.Delete(cuentaSeleccionada.id);
                        cuentas.RemoveAll(c => c.id == cuentaSeleccionada.id);
                        cuentasBindingSource.DataSource = null;
                        cuentasBindingSource.DataSource = cuentas;
                        MessageBox.Show("Cuenta eliminada", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {

                if (cuentaSeleccionada != null)
                {
                    Rubros rubroSeleccionado = (Rubros)cbRubro.SelectedItem;

                    cuentaSeleccionada.descripcion = tbDescripcion.Text;
                    cuentaSeleccionada.rubro = rubroSeleccionado;

                    NCuentas.Update(cuentaSeleccionada);
                    cuentas = NCuentas.Get();
                    cuentasBindingSource.DataSource = null;
                    cuentasBindingSource.DataSource = cuentas;

                    MessageBox.Show("Cuenta modificada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            

            if (tbFiltro.Text != "")
            {
                string descripcion=tbFiltro.Text;
                cuentasBindingSource.DataSource = null;
                cuentasBindingSource.DataSource = cuentas.Where(c => c.rubro.descripcion == descripcion).ToList();
            }
            else
            {
                int tipoSeleccionado = (int)cbFiltroTipo.SelectedValue;
                cuentasBindingSource.DataSource = null;
                cuentasBindingSource.DataSource = cuentas
                    .Where(c => c.rubro != null && c.rubro.id == tipoSeleccionado)
            .ToList();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            cuentasBindingSource.DataSource = null;
            cuentasBindingSource.DataSource = cuentas;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            PInformeCuentas informeCuentas = new PInformeCuentas(cuentas);
            informeCuentas.Show();
        }

        private void dataGridView1_SelectionChanged_1(object sender, EventArgs e)
        {
            cuentaSeleccionada = (Cuentas)cuentasBindingSource.Current;
            if (cuentaSeleccionada != null)
            {
                tbDescripcion.Text = cuentaSeleccionada.descripcion;
                cbRubro.SelectedValue = cuentaSeleccionada.rubro.id;
            }
        }
    }
}
