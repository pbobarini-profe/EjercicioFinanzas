using Modelos;
using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EjercicioFinanzas
{
    public partial class PComprobantes : Form
    {
        public Comprobantes comp;
        public TipoComprobantes tipo = new TipoComprobantes();
        public List<Comprobantes> listaComprobantes = new List<Comprobantes>();
        public List<DtoComprobantes> dtoComprobantes = new List<DtoComprobantes>();
        public PComprobantes()
        {
            InitializeComponent();
        }

        private void PComprobantes_Load(object sender, EventArgs e)
        {
            dtoComprobantes = NComprobantes.GetAllDto();
            try
            {
                var tipos = NTipoComprobante.Get(); //VINCULACIÓN MANUAL AL COMBOBOX. AL VINCULARLO CON EL DISEÑADOR ME DABA ERROR
                comboBox1.DataSource = null;
                comboBox1.DataSource = tipos;
                comboBox1.DisplayMember = "descripcion";
                comboBox1.ValueMember = "id";
                
                if (tipos.Count > 0) comboBox1.SelectedIndex = 0;

                var tipoSeleccionado = (TipoComprobantes)comboBox1.SelectedItem;
                listaComprobantes = NComprobantes.GetById(tipoSeleccionado);
                dtoComprobantes = NComprobantes.GetDto(tipoSeleccionado);
                UpdateDtoDataGrid();
                //dtoComprobantesBindingSource.DataSource = dtoComprobantes; <--- ERROR
            }
            catch(Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void Clean()
        {
            labelId.Text = string.Empty;
            txtDescripcion.Clear();
            txtNumero.Clear();
            txtMonto.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
        }
        public void UpdateDtoDataGrid() //REFRESCAR LA GRILLA
        {
            dtoComprobantes = NComprobantes.GetAllDto();
            dtoComprobantesBindingSource.DataSource = null;
            dtoComprobantesBindingSource.DataSource = dtoComprobantes;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            /* ESTO NO SIRVE
            if (comboBox1.SelectedItem == null) return;
            var tipoSeleccionado = (TipoComprobantes)comboBox1.SelectedItem;
            try
            {
                listaComprobantes = NComprobantes.GetById(tipoSeleccionado);
                UpdateDtoDataGrid();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }*/
        }

        //--------------------BOTONES--------------------
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                //VALIDACIÓN
                if (string.IsNullOrWhiteSpace(txtDescripcion.Text) || string.IsNullOrWhiteSpace(txtMonto.Text) || string.IsNullOrWhiteSpace(txtNumero.Text))
                {
                    MessageBox.Show("Hay campos vacíos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
                TipoComprobantes tipoSeleccionado = (TipoComprobantes)comboBox1.SelectedItem;
                string desc = txtDescripcion.Text;
                string num = txtNumero.Text;
                decimal mont = decimal.Parse(txtMonto.Text.Replace(",","."),System.Globalization.CultureInfo.InvariantCulture);
                DateTime fecha = dateTimePicker1.Value;
                Comprobantes comp = new Comprobantes
                {
                    descripcion = desc,
                    numero = num,
                    monto = mont,
                    fecha = fecha,
                    tipoComprobante = tipoSeleccionado
                };
                listaComprobantes.Add(comp);
                NComprobantes.Create(comp);
                MessageBox.Show("¡Registro completado!", "Exito", MessageBoxButtons.OK);
                UpdateDtoDataGrid();
                Clean();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            //string.IsNullOrWhiteSpace(txtDescripcion.Text) || string.IsNullOrWhiteSpace(txtMonto.Text) || string.IsNullOrWhiteSpace(txtNumero.Text) || comboBox1.SelectedItem == null || labelId.Text == null
            try
            {
                if (string.IsNullOrWhiteSpace(labelId.Text))
                {
                    MessageBox.Show("Hay campos vacíos o no seleccionaste un tipo de comprobante.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
                int id = int.Parse(labelId.Text);
                DialogResult result = MessageBox.Show("Desea borrar el registro?", "Confirmacion eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    TipoComprobantes tipoSeleccionado = (TipoComprobantes)comboBox1.SelectedItem;
                    Comprobantes comp = new Comprobantes
                    {
                        id = id,
                        descripcion = txtDescripcion.Text,
                        numero = txtNumero.Text,
                        monto = decimal.Parse(txtMonto.Text),
                        fecha = dateTimePicker1.Value,
                        tipoComprobante = tipoSeleccionado
                    };
                    NComprobantes.Delete(comp);
                    MessageBox.Show("¡Registro eliminado con muchisimo éxito!", "Exito", MessageBoxButtons.OK);
                    UpdateDtoDataGrid();
                    Clean();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(labelId.Text))
                {
                    MessageBox.Show("Hay campos vacíos o no seleccionaste un tipo de comprobante.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }
                int id = int.Parse(labelId.Text);
                DialogResult result = MessageBox.Show("Desea modificar el registro?", "Confirmacion eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    TipoComprobantes tipoSeleccionado = (TipoComprobantes)comboBox1.SelectedItem;
                    Comprobantes comp = new Comprobantes
                    {
                        id = id,
                        descripcion = txtDescripcion.Text,
                        numero = txtNumero.Text,
                        monto = decimal.Parse(txtMonto.Text),
                        fecha = dateTimePicker1.Value,
                        tipoComprobante = tipoSeleccionado
                    };
                    NComprobantes.Update(comp);
                    MessageBox.Show("¡Registro modificado con muchisimo éxito!", "Exito", MessageBoxButtons.OK);
                    UpdateDtoDataGrid();
                    Clean();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime desde = dateDesde.Value.Date;
                DateTime hasta = dateHasta.Value.Date;

                if (desde > hasta)
                {
                    MessageBox.Show("Las fechas son incorrectas. La fecha 'Desde' no puede ser mayor que 'Hasta' (Error temporal)");
                    return;
                }
                var listaFiltrada = dtoComprobantes.Where(c => c.Fecha.Date >= desde && c.Fecha.Date <= hasta).ToList(); //USO LINQ PARA FILTRAR LA LISTA
                if (listaFiltrada.Count == 0) MessageBox.Show("No se encontraron comprobantes por esas fechas", "Error", MessageBoxButtons.OK);
                dtoComprobantesBindingSource.DataSource = listaFiltrada;
                dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDesfiltrar_Click(object sender, EventArgs e)
        {
            try
            {
                dateDesde.Value = DateTime.Now;
                dateHasta.Value = DateTime.Now;
                UpdateDtoDataGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Clean();
        }

        //SELECCION DESDE EL DATAGRID //SELECCIONA POR FILA, NO POR CELDA
        private void dataGridView1_SelectionChanged(object sender, EventArgs e) 
        {
            if (dtoComprobantesBindingSource.Current == null) return; // <--- VALIDACIÓN POR SI NO SE ESTÁ SELECCIONANDO NINGÚN ELEMENTO

            //A DIFERENCIA DE TIPO COMPROBANTES, SE SELECCIONA TODO EL ELEMENTO, Y NO SOLAMENTE UNA CELDA (PODÍA SELECCIONAR ID O DESC. POR SEPARADO)
            DtoComprobantes seleccion = (DtoComprobantes)dtoComprobantesBindingSource.Current;
            labelId.Text = seleccion.Id.ToString();
            txtDescripcion.Text = seleccion.Descripcion.ToString();
            txtMonto.Text = seleccion.Monto.ToString();
            txtNumero.Text = seleccion.Numero.ToString();
            comboBox1.SelectedIndex = comboBox1.FindStringExact(seleccion.TipoComprobante);
            
        }

        //REPORTE POR COMPROBANTE SELECCIONADO
        private void btnReporte_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(labelId.Text))
            {
                MessageBox.Show("Seleccioná un comprobante para mostrar", "Error", MessageBoxButtons.OK);
                return;
            }
            int id = int.Parse(labelId.Text);
            PReporte pReporte = new PReporte(id);
            pReporte.Show();
        }
    }
}
