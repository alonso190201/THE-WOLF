using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TRABAJO_GRUPAL
{
    public partial class Form4 : Form
    {
        private const double pagoHora = 20.0;
        private const double pagoExtra = 25.0;
        public Form4()
        {
            InitializeComponent();

            // Cargar ComboBox con 5 trabajadores
            cmbTrabajador.Items.Add("Trabajador 1");
            cmbTrabajador.Items.Add("Trabajador 2");
            cmbTrabajador.Items.Add("Trabajador 3");
            cmbTrabajador.Items.Add("Trabajador 4");
            cmbTrabajador.Items.Add("Trabajador 5");

            // Configurar columnas del DataGridView
            dgvPagos.ColumnCount = 6;
            dgvPagos.Columns[0].Name = "Trabajador";
            dgvPagos.Columns[1].Name = "Horas Normales";
            dgvPagos.Columns[2].Name = "Horas Extras";
            dgvPagos.Columns[3].Name = "Pago Normal";
            dgvPagos.Columns[4].Name = "Pago Extra";
            dgvPagos.Columns[5].Name = "Pago Total";
            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            lblMensaje.Text = ""; // limpiar mensaje

            // Validar selección de trabajador
            if (cmbTrabajador.SelectedIndex == -1)
            {
                lblMensaje.Text = "❌ Seleccione un trabajador.";
                return;
            }

            // Validar horas normales
            if (!int.TryParse(txtHoras.Text, out int horas) || horas <= 0)
            {
                lblMensaje.Text = "❌ Ingrese horas normales válidas (> 0).";
                return;
            }

            // Validar horas extras
            if (!int.TryParse(txtExtras.Text, out int horasExtras) || horasExtras < 0)
            {
                lblMensaje.Text = "❌ Ingrese horas extras válidas (≥ 0).";
                return;
            }

            // Cálculos
            double pagoNormal = horas * pagoHora;
            double pagoExtraTotal = horasExtras * pagoExtra;
            double pagoTotal = pagoNormal + pagoExtraTotal;

            // Agregar al DataGridView
            dgvPagos.Rows.Add(
                cmbTrabajador.SelectedItem.ToString(),
                horas,
                horasExtras,
                pagoNormal,
                pagoExtraTotal,
                pagoTotal
            );

            // Limpiar campos de entrada
            txtHoras.Clear();
            txtExtras.Clear();
            cmbTrabajador.SelectedIndex = -1;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double totalGeneral = 0;

            foreach (DataGridViewRow row in dgvPagos.Rows)
            {
                if (row.Cells[5].Value != null)
                {
                    totalGeneral += Convert.ToDouble(row.Cells[5].Value);
                }
            }

            lstResumen.Items.Clear();
            lstResumen.Items.Add($"TOTAL a pagar a los {dgvPagos.Rows.Count} trabajadores: S/. {totalGeneral:0.00}");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvPagos.Rows.Clear();
            lstResumen.Items.Clear();
            txtHoras.Clear();
            txtExtras.Clear();
            cmbTrabajador.SelectedIndex = -1;
            lblMensaje.Text = "";
        }
    }
}
