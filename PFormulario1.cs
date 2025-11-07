using Modelos;
using Negocio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace EjercicioFinanzas
{
    public partial class PFormulario1 : Form
    {
        private int _comprobanteIdDefault;
        public PFormulario1()
        {
            InitializeComponent();

            Load += PFormulario1_Load;
        }

        private void PFormulario1_Load(object sender, EventArgs e)
        {
            _comprobanteIdDefault = NComprobantes.GetDefaultId();
            CargarCombos();
            ConfigurarGrid();
            ActualizarGrilla();
        }

        private void CargarCombos()
        {
            var cuentas = NCuentas.GetAll();
            cbCuenta.DisplayMember = "descripcion";
            cbCuenta.ValueMember = "id";
            cbCuenta.DataSource = cuentas;

            var asientos = NAsientos.GetAll();
            cbAsiento.DisplayMember = "descripcion";
            cbAsiento.ValueMember = "id";
            cbAsiento.DataSource = asientos;

            cbDebeHaber.DataSource = null;
            cbDebeHaber.Items.Clear();
            cbDebeHaber.DropDownStyle = ComboBoxStyle.DropDownList;

            cbDebeHaber.DisplayMember = "Value"; 
            cbDebeHaber.ValueMember = "Key";   
            cbDebeHaber.DataSource = new List<KeyValuePair<int, string>>
            {
                new KeyValuePair<int,string>(1, "1 - Debe"),
                new KeyValuePair<int,string>(2, "2 - Haber")
            };
        }

        private void ConfigurarGrid()
        {
            dgvMovimientos.AutoGenerateColumns = false;
            dgvMovimientos.Columns.Clear();

            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colId",
                DataPropertyName = "id",
                HeaderText = "Id",
                Width = 60
            });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCuenta",
                DataPropertyName = "cuenta",
                HeaderText = "Cuenta",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAsiento",
                DataPropertyName = "asiento",
                HeaderText = "Asiento",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colMonto",
                DataPropertyName = "monto",
                HeaderText = "Monto",
                Width = 100
            });
            dgvMovimientos.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDH",
                DataPropertyName = "debeHaber",
                HeaderText = "D/H (1/2)",
                Width = 90
            });
        }

        private void ActualizarGrilla()
        {
            dgvMovimientos.DataSource = NMovimientos.GetListado();
            dgvMovimientos.ClearSelection();
        }

        private bool TryBuildMovimientoFromUI(out Movimientos mov, out int asientoId)
        {
            mov = null;
            asientoId = 0;

            if (cbCuenta.SelectedValue == null || cbAsiento.SelectedValue == null || cbDebeHaber.SelectedValue == null)
                return false;

            if (!decimal.TryParse(txtMonto.Text.Trim(), out decimal monto) || monto < 0)
                return false;

            asientoId = (int)cbAsiento.SelectedValue;
            int debeHaber = (int)cbDebeHaber.SelectedValue;

            mov = new Movimientos
            {
                id = string.IsNullOrWhiteSpace(txtId.Text) ? 0 : int.Parse(txtId.Text),
                cuenta = new Cuentas { id = (int)cbCuenta.SelectedValue },
                comprobante = new Comprobantes { id = _comprobanteIdDefault },
                debeHaber = debeHaber,
                monto = monto
            };

            return true;
        }

        private void LimpiarEntrada()
        {
            txtId.Text = "";
            txtMonto.Text = "";
            if (cbCuenta.Items.Count > 0) cbCuenta.SelectedIndex = 0;
            if (cbAsiento.Items.Count > 0) cbAsiento.SelectedIndex = 0;
            if (cbDebeHaber.Items.Count > 0) cbDebeHaber.SelectedIndex = 0;
        }

        private void button1_Click(object sender, EventArgs e) 
        {
            try
            {
                if (!TryBuildMovimientoFromUI(out var mov, out var asientoId))
                    throw new Exception("Complete los campos y verifique que el monto sea un entero ≥ 0.");

                int nuevoId = NMovimientos.Create(mov, asientoId);
                MessageBox.Show($"Registro agregado (Id {nuevoId}).", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ActualizarGrilla();
                LimpiarEntrada();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e) 
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                    throw new Exception("Seleccione una fila o escriba el Id a eliminar.");

                int id = int.Parse(txtId.Text);
                if (MessageBox.Show($"¿Eliminar movimiento {id}?", "Confirmar",
                                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    NMovimientos.Delete(id);
                    MessageBox.Show("Registro eliminado.", "OK",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ActualizarGrilla();
                    LimpiarEntrada();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e) 
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtId.Text))
                    throw new Exception("Seleccione una fila o escriba el Id a modificar.");
                if (!TryBuildMovimientoFromUI(out var mov, out var asientoId))
                    throw new Exception("Complete los campos y verifique el monto.");
                mov.id = int.Parse(txtId.Text);
                NMovimientos.Update(mov, asientoId);

                MessageBox.Show("Registro modificado.", "OK",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ActualizarGrilla();
                LimpiarEntrada();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvMovimientos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvMovimientos.Rows[e.RowIndex];
            txtId.Text = row.Cells["colId"].Value?.ToString() ?? "";
            txtMonto.Text = row.Cells["colMonto"].Value?.ToString() ?? "";

            var cuentaDesc = row.Cells["colCuenta"].Value?.ToString();
            if (!string.IsNullOrEmpty(cuentaDesc))
            {
                for (int i = 0; i < cbCuenta.Items.Count; i++)
                {
                    var c = (Cuentas)cbCuenta.Items[i];
                    if (string.Equals(c.descripcion, cuentaDesc, StringComparison.OrdinalIgnoreCase))
                    {
                        cbCuenta.SelectedIndex = i;
                        break;
                    }
                }
            }

            var asientoDesc = row.Cells["colAsiento"].Value?.ToString();
            if (!string.IsNullOrEmpty(asientoDesc))
            {
                for (int i = 0; i < cbAsiento.Items.Count; i++)
                {
                    var a = (Asientos)cbAsiento.Items[i];
                    if (string.Equals(a.descripcion, asientoDesc, StringComparison.OrdinalIgnoreCase))
                    {
                        cbAsiento.SelectedIndex = i;
                        break;
                    }
                }
            }

            var dhStr = row.Cells["colDH"].Value?.ToString();
            if (int.TryParse(dhStr, out var dh))
            {
                cbDebeHaber.SelectedValue = dh;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PFormulario2 form2 = new PFormulario2();
            form2.Show();
        }

        private void btnVerReporte_Click(object sender, EventArgs e)
        {
            var detalles = NMovimientos.GetListado();

            var lista = detalles.Select(d => new DtoInforme
            {
                id = d.id,
                cuenta = d.cuenta,
                asiento = d.asiento,
                debeHaber = d.debeHaber,
                monto = d.monto
            }).ToList();

            using (var frm = new PReporte())
            {
                frm.ShowDialog(this);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (var frm = new PReporte())
            {
                frm.ShowDialog(this);
            }
        }
    }
}
