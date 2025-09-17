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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();


            dgvNotas.RowCount = 4;
            dgvNotas.ColumnCount = 5;

            dgvNotas.Columns[0].HeaderText = "Curso 1";
            dgvNotas.Columns[1].HeaderText = "Curso 2";
            dgvNotas.Columns[2].HeaderText = "Curso 3";
            dgvNotas.Columns[3].HeaderText = "Curso 4";
            dgvNotas.Columns[4].HeaderText = "Curso 5";

            dgvNotas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Cargar datos de ejemplo
            double[,] datosEjemplo = {
                {15, 12, 18, 10, 14},
                { 8, 11,  9, 13, 10},
                {17, 16, 15, 14, 18},
                {10, 14, 11, 12, 13}
            };

            for (int i = 0; i < datosEjemplo.GetLength(0); i++)
            {
                for (int j = 0; j < datosEjemplo.GetLength(1); j++)
                {
                    dgvNotas.Rows[i].Cells[j].Value = datosEjemplo[i, j];
                }
            }

        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            int N = dgvNotas.RowCount;
            int M = dgvNotas.ColumnCount;

            double[,] A = new double[N, M];

            // Leer datos de DataGridView
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    if (dgvNotas.Rows[i].Cells[j].Value != null)
                    {
                        A[i, j] = Convert.ToDouble(dgvNotas.Rows[i].Cells[j].Value);
                    }
                }
            }

            // Limpiar listbox
            lstPromediosEstudiantes.Items.Clear();
            lstResultadosCursos.Items.Clear();

            // a) Promedio de cada estudiante
            for (int i = 0; i < N; i++)
            {
                double suma = 0;
                for (int j = 0; j < M; j++)
                {
                    suma += A[i, j];
                }
                double promedio = suma / M;
                lstPromediosEstudiantes.Items.Add($"Estudiante {i + 1}: {promedio:0.00}");
            }

            // b, c, d) Aprobados, desaprobados y promedio de cada curso
            for (int j = 0; j < M; j++)
            {
                int aprobados = 0, desaprobados = 0;
                double suma = 0;

                for (int i = 0; i < N; i++)
                {
                    suma += A[i, j];
                    if (A[i, j] >= 11)
                        aprobados++;
                    else
                        desaprobados++;
                }

                double promedioCurso = suma / N;
                lstResultadosCursos.Items.Add($"Curso {j + 1}: Aprobados = {aprobados}, Desaprobados = {desaprobados}, Promedio = {promedioCurso:0.00}");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            lstPromediosEstudiantes.Items.Clear();
            lstResultadosCursos.Items.Clear();

            foreach (DataGridViewRow row in dgvNotas.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Value = null;
                }
            }
        }
    }
}
