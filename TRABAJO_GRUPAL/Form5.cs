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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();

            // Llenar combo con los 5 estudiantes
            cmbEstudiante.Items.Add("Estudiante 1");
            cmbEstudiante.Items.Add("Estudiante 2");
            cmbEstudiante.Items.Add("Estudiante 3");
            cmbEstudiante.Items.Add("Estudiante 4");
            cmbEstudiante.Items.Add("Estudiante 5");

            // Configurar columnas del DataGridView
            dgvNotas.ColumnCount = 6;
            dgvNotas.Columns[0].Name = "Estudiante";
            dgvNotas.Columns[1].Name = "Práctica";
            dgvNotas.Columns[2].Name = "Trabajos";
            dgvNotas.Columns[3].Name = "Examen Final";
            dgvNotas.Columns[4].Name = "Nota Final";
            dgvNotas.Columns[5].Name = "Estado";
            dgvNotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            // Validar selección
            if (cmbEstudiante.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un estudiante.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar notas
            if (!double.TryParse(txtPractica.Text, out double practica) ||
                !double.TryParse(txtTrabajos.Text, out double trabajos) ||
                !double.TryParse(txtExamen.Text, out double examen))
            {
                MessageBox.Show("Ingrese valores numéricos válidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Calcular nota final
            double notaFinal = (practica * 0.3) + (trabajos * 0.3) + (examen * 0.4);

            // Determinar estado
            string estado;
            if (notaFinal > 10 && notaFinal <= 20)
            {
                estado = "Aprobado";
            }
            else if (notaFinal > 2 && notaFinal <= 10)
            {
                estado = "Desaprobado";
            }
            else
            {
                estado = "Abandono";
            }

            // Agregar fila al DataGridView
            dgvNotas.Rows.Add(
                cmbEstudiante.SelectedItem.ToString(),
                practica,
                trabajos,
                examen,
                notaFinal.ToString("0.00"),
                estado
            );

            // Limpiar entradas
            txtPractica.Clear();
            txtTrabajos.Clear();
            txtExamen.Clear();
            cmbEstudiante.SelectedIndex = -1;
        }

        private void btnResumen_Click(object sender, EventArgs e)
        {
            int aprobados = 0, desaprobados = 0, abandonos = 0;

            foreach (DataGridViewRow row in dgvNotas.Rows)
            {
                if (row.Cells[5].Value != null)
                {
                    string estado = row.Cells[5].Value.ToString();
                    if (estado == "Aprobado") aprobados++;
                    else if (estado == "Desaprobado") desaprobados++;
                    else if (estado == "Abandono") abandonos++;
                }
            }

            lstResumen.Items.Clear();
            lstResumen.Items.Add($"Aprobados: {aprobados}");
            lstResumen.Items.Add($"Desaprobados: {desaprobados}");
            lstResumen.Items.Add($"Abandonos: {abandonos}");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            dgvNotas.Rows.Clear();
            lstResumen.Items.Clear();
            txtPractica.Clear();
            txtTrabajos.Clear();
            txtExamen.Clear();
            cmbEstudiante.SelectedIndex = -1;
        }
    }
}
