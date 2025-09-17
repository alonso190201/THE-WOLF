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
    public partial class Form1 : Form
    {
        private List<Cliente> clientes;
        public Form1()
        {
            InitializeComponent();
            InicializarClientes();
            ConfigurarDGV();
        }

        private void ConfigurarDGV()
        {
            // Limpiar cualquier configuración previa
            dgvBanco.Columns.Clear();
            dgvBanco.Rows.Clear();

            // Agregar columnas personalizadas
            dgvBanco.Columns.Add("Cliente", "CLIENTE");
            dgvBanco.Columns.Add("Cantidad", "CANTIDAD");
            dgvBanco.Columns.Add("Modalidad", "MODALIDAD");
            dgvBanco.Columns.Add("SaldoTotal", "SALDO TOTAL");
        }

        private void InicializarClientes()
        {
            clientes = new List<Cliente>
            {
                new Cliente("Alonso"),
                new Cliente("Ángel"),
                new Cliente("Adrián")
            };

            // Cargar nombres en el ComboBox
            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nombre";
        }

        private void CargarClientes()
        {
            // ComboBox
            cmbCliente.DataSource = null;
            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nombre";

            // DataGridView
            dgvBanco.DataSource = null;
            dgvBanco.DataSource = clientes;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDeposito_Click(object sender, EventArgs e)
        {
            Cliente clienteSeleccionado = (Cliente)cmbCliente.SelectedItem;

            if (double.TryParse(txtDeposito.Text, out double monto) && monto > 0)
            {
                clienteSeleccionado.Depositar(monto);

                // Agregar fila al DataGridView
                dgvBanco.Rows.Add(clienteSeleccionado.Nombre, monto, "Depósito", clienteSeleccionado.Saldo);

                MessageBox.Show($"Depósito de {monto:C} realizado a {clienteSeleccionado.Nombre}");
                txtDeposito.Clear();
            }
            else
            {
                MessageBox.Show("Ingrese un monto válido.");
            }
        }

        private void btnRetiro_Click(object sender, EventArgs e)
        {
            Cliente clienteSeleccionado = (Cliente)cmbCliente.SelectedItem;

            if (double.TryParse(txtRetiro.Text, out double monto) && monto > 0)
            {
                if (clienteSeleccionado.Retirar(monto))
                {
                    // Agregar fila al DataGridView
                    dgvBanco.Rows.Add(clienteSeleccionado.Nombre, monto, "Retiro", clienteSeleccionado.Saldo);

                    MessageBox.Show($"Retiro de {monto:C} realizado a {clienteSeleccionado.Nombre}");
                }
                else
                {
                    MessageBox.Show("Saldo insuficiente.");
                }
                txtRetiro.Clear();
            }
            else
            {
                MessageBox.Show("Ingrese un monto válido.");
            }
        }
    }
}
