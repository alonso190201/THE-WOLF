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
    public partial class Form2 : Form
    {
        private List<Contacto> contactos = new List<Contacto>();
        public Form2()
        {
            InitializeComponent();
            ActualizarGrid();
        }

        private void ActualizarGrid()
        {
            dgvContactos.DataSource = null;
            dgvContactos.DataSource = contactos;
        }

        private void dgvContactos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.");
                return;
            }

            Contacto nuevo = new Contacto(txtNombre.Text, txtTelefono.Text, txtEmail.Text);
            contactos.Add(nuevo);

            ActualizarGrid();
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvContactos.CurrentRow != null)
            {
                int index = dgvContactos.CurrentRow.Index;
                contactos.RemoveAt(index);
                ActualizarGrid();
            }
            else
            {
                MessageBox.Show("Seleccione un contacto para eliminar.");
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombreBuscar = txtBuscar.Text.ToLower();

            var filtrados = contactos
                .Where(c => c.Nombre.ToLower().Contains(nombreBuscar))
                .ToList();

            dgvContactos.DataSource = null;
            dgvContactos.DataSource = filtrados;
        }
    }
}
