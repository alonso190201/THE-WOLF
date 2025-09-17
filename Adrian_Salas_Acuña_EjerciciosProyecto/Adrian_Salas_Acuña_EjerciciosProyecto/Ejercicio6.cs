using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Adrian_Salas_Acuña_EjerciciosProyecto
{
    public partial class Ejercicio6 : Form
    {
        // Almacenar las 5 puntuaciones por cada turno y especialidad
        private readonly Dictionary<string, List<double>[]> puntuacionesTurnos = new Dictionary<string, List<double>[]>();

        // Promedios calculados para mostrar en la tabla
        private readonly Dictionary<string, double[]> promediosTurnos = new Dictionary<string, double[]>();

        private readonly string[] especialidades = { "Pediatría", "Ginecología", "Internista", "Neurología" };
        private readonly string[] turnos = { "Turno 1", "Turno 2", "Turno 3", "Turno 4" };

        public Ejercicio6()
        {
            InitializeComponent();
            InicializarEstructurasDatos();
            ConfigurarFormulario();
            InicializarDatos();
        }

        private void InicializarEstructurasDatos()
        {
            // Inicializar las estructuras para almacenar puntuaciones
            foreach (string turno in turnos)
            {
                puntuacionesTurnos[turno] = new List<double>[4]; // 4 especialidades
                promediosTurnos[turno] = new double[4];

                for (int i = 0; i < 4; i++)
                {
                    puntuacionesTurnos[turno][i] = new List<double>(); // Lista para las 5 puntuaciones
                }
            }
        }

        private void Ejercicio6_Load(object sender, EventArgs e)
        {
            // Se ejecuta al cargar el formulario
        }

        private void ConfigurarFormulario()
        {
            // Configurar el DataGridView de turnos con los encabezados
            dgvTurnos.Columns.Clear();
            dgvTurnos.ColumnCount = 5;
            dgvTurnos.Columns[0].Name = "Turno";
            dgvTurnos.Columns[1].Name = "Pediatría";
            dgvTurnos.Columns[2].Name = "Ginecología";
            dgvTurnos.Columns[3].Name = "Internista";
            dgvTurnos.Columns[4].Name = "Neurología";

            // Estilo adicional de celdas
            dgvTurnos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(187, 222, 251);
            dgvTurnos.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvTurnos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            // Configurar el DataGridView de resultados
            ConfigurarDataGridViewResultados();
        }

        private void ConfigurarDataGridViewResultados()
        {
            dgvResultados.Columns.Clear();
            dgvResultados.ColumnCount = 6;
            dgvResultados.Columns[0].Name = "Métrica";
            dgvResultados.Columns[1].Name = "Turno 1";
            dgvResultados.Columns[2].Name = "Turno 2";
            dgvResultados.Columns[3].Name = "Turno 3";
            dgvResultados.Columns[4].Name = "Turno 4";
            dgvResultados.Columns[5].Name = "Resultado";

            // Estilo adicional de celdas
            dgvResultados.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 230, 201);
            dgvResultados.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvResultados.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 255, 248);
        }

        private void InicializarDatos()
        {
            ActualizarTablaPromedios();
            dgvResultados.Rows.Clear();
        }

        private void ActualizarTablaPromedios()
        {
            dgvTurnos.Rows.Clear();

            for (int i = 0; i < turnos.Length; i++)
            {
                var fila = new object[5];
                fila[0] = turnos[i];
                for (int j = 0; j < 4; j++)
                {
                    if (puntuacionesTurnos[turnos[i]][j].Count > 0)
                    {
                        promediosTurnos[turnos[i]][j] = puntuacionesTurnos[turnos[i]][j].Average();
                        fila[j + 1] = promediosTurnos[turnos[i]][j].ToString("F1");
                    }
                    else
                    {
                        promediosTurnos[turnos[i]][j] = 0;
                        fila[j + 1] = "Sin datos";
                    }
                }
                dgvTurnos.Rows.Add(fila);
            }
        }

        private void BtnIngresarDatos_Click(object sender, EventArgs e)
        {
            MostrarFormularioIngresoDatos();
        }

        private void MostrarFormularioIngresoDatos()
        {
            Form formIngreso = new Form
            {
                Text = "Ingresar Puntuaciones por Turno y Especialidad",
                Size = new Size(800, 600),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Panel panelScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20)
            };

            int yPos = 20;

            // Crear controles para cada turno y especialidad
            Dictionary<string, TextBox[]> controlesIngreso = new Dictionary<string, TextBox[]>();

            foreach (string turno in turnos)
            {
                // Label del turno
                Label lblTurno = new Label
                {
                    Text = turno,
                    Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(25, 118, 210),
                    Location = new Point(20, yPos),
                    Size = new Size(100, 25)
                };
                panelScroll.Controls.Add(lblTurno);
                yPos += 35;

                controlesIngreso[turno] = new TextBox[4 * 5]; // 4 especialidades × 5 puntuaciones

                for (int esp = 0; esp < 4; esp++)
                {
                    // Label de especialidad
                    Label lblEsp = new Label
                    {
                        Text = especialidades[esp] + ":",
                        Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                        Location = new Point(40, yPos),
                        Size = new Size(100, 20)
                    };
                    panelScroll.Controls.Add(lblEsp);

                    // 5 TextBoxes para las puntuaciones
                    for (int punt = 0; punt < 5; punt++)
                    {
                        TextBox txtPuntuacion = new TextBox
                        {
                            Size = new Size(50, 25),
                            Location = new Point(150 + (punt * 60), yPos),
                            MaxLength = 1,
                            TextAlign = HorizontalAlignment.Center,
                            Font = new Font("Segoe UI", 10F)
                        };

                        // Validación para solo permitir números del 1 al 5
                        txtPuntuacion.KeyPress += (s, e) =>
                        {
                            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8) // 8 = backspace
                                e.Handled = true;
                            else if (char.IsDigit(e.KeyChar) && (e.KeyChar < '1' || e.KeyChar > '5'))
                                e.Handled = true;
                        };

                        // Cargar datos existentes si los hay
                        if (puntuacionesTurnos[turno][esp].Count > punt)
                        {
                            txtPuntuacion.Text = puntuacionesTurnos[turno][esp][punt].ToString("F0");
                        }

                        controlesIngreso[turno][esp * 5 + punt] = txtPuntuacion;
                        panelScroll.Controls.Add(txtPuntuacion);

                        // Label para indicar la puntuación
                        Label lblNum = new Label
                        {
                            Text = $"P{punt + 1}",
                            Font = new Font("Segoe UI", 8F),
                            Location = new Point(150 + (punt * 60), yPos + 25),
                            Size = new Size(50, 15),
                            TextAlign = ContentAlignment.MiddleCenter
                        };
                        panelScroll.Controls.Add(lblNum);
                    }

                    yPos += 50;
                }
                yPos += 20;
            }

            // Botones
            Button btnGuardar = new Button
            {
                Text = "Guardar Datos",
                Size = new Size(120, 40),
                Location = new Point(200, yPos),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnGuardar.FlatAppearance.BorderSize = 0;

            Button btnCancelar = new Button
            {
                Text = "Cancelar",
                Size = new Size(100, 40),
                Location = new Point(340, yPos),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnCancelar.FlatAppearance.BorderSize = 0;

            btnGuardar.Click += (s, ev) =>
            {
                try
                {
                    // Guardar todos los datos ingresados
                    foreach (string turno in turnos)
                    {
                        for (int esp = 0; esp < 4; esp++)
                        {
                            puntuacionesTurnos[turno][esp].Clear();
                            for (int punt = 0; punt < 5; punt++)
                            {
                                var textBox = controlesIngreso[turno][esp * 5 + punt];
                                if (!string.IsNullOrWhiteSpace(textBox.Text))
                                {
                                    if (double.TryParse(textBox.Text, out double valor) && valor >= 1 && valor <= 5)
                                    {
                                        puntuacionesTurnos[turno][esp].Add(valor);
                                    }
                                }
                            }
                        }
                    }

                    ActualizarTablaPromedios();
                    formIngreso.DialogResult = DialogResult.OK;
                    formIngreso.Close();

                    MessageBox.Show("Datos guardados correctamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al guardar los datos: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnCancelar.Click += (s, ev) =>
            {
                formIngreso.DialogResult = DialogResult.Cancel;
                formIngreso.Close();
            };

            panelScroll.Controls.AddRange(new Control[] { btnGuardar, btnCancelar });
            formIngreso.Controls.Add(panelScroll);
            formIngreso.ShowDialog(this);
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            // Verificar que hay datos ingresados
            bool hayDatos = false;
            foreach (string turno in turnos)
            {
                for (int esp = 0; esp < 4; esp++)
                {
                    if (puntuacionesTurnos[turno][esp].Count > 0)
                    {
                        hayDatos = true;
                        break;
                    }
                }
                if (hayDatos) break;
            }

            if (!hayDatos)
            {
                MessageBox.Show("Debe ingresar datos antes de realizar el análisis.",
                    "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CalcularAnalisis();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            dgvResultados.Rows.Clear();
            lblResultados.Text = "Resultados del análisis:";
            lblResultados.ForeColor = Color.FromArgb(25, 118, 210);
        }

        private void CalcularAnalisis()
        {
            dgvResultados.Rows.Clear();

            try
            {
                // Calcular promedios generales por turno
                var promediosPorTurno = new double[4];
                for (int i = 0; i < 4; i++)
                {
                    double suma = 0;
                    int count = 0;
                    for (int j = 0; j < 4; j++)
                    {
                        if (promediosTurnos[turnos[i]][j] > 0)
                        {
                            suma += promediosTurnos[turnos[i]][j];
                            count++;
                        }
                    }
                    promediosPorTurno[i] = count > 0 ? suma / count : 0;
                }

                // Calcular promedios por especialidad
                var promediosPorEspecialidad = new double[4];
                for (int j = 0; j < 4; j++)
                {
                    double suma = 0;
                    int count = 0;
                    for (int i = 0; i < 4; i++)
                    {
                        if (promediosTurnos[turnos[i]][j] > 0)
                        {
                            suma += promediosTurnos[turnos[i]][j];
                            count++;
                        }
                    }
                    promediosPorEspecialidad[j] = count > 0 ? suma / count : 0;
                }

                // Agregar filas de resultados
                string[] promediosTurnoStr = new string[4];
                for (int i = 0; i < 4; i++)
                {
                    promediosTurnoStr[i] = promediosPorTurno[i] > 0 ? promediosPorTurno[i].ToString("F2") : "N/A";
                }
                
                double promedioGeneral = 0;
                int countValidos = 0;
                for (int i = 0; i < promediosPorTurno.Length; i++)
                {
                    if (promediosPorTurno[i] > 0)
                    {
                        promedioGeneral += promediosPorTurno[i];
                        countValidos++;
                    }
                }
                
                string promedioGeneralStr = countValidos > 0 ? (promedioGeneral / countValidos).ToString("F2") : "N/A";
                
                AgregarFilaResultado("Promedio por Turno",
                    promediosTurnoStr,
                    $"Promedio General: {promedioGeneralStr}");

                AgregarFilaResultado("Promedio por Especialidad",
                    new string[] {
                        $"Ped: {promediosPorEspecialidad[0]:F2}",
                        $"Gin: {promediosPorEspecialidad[1]:F2}",
                        $"Int: {promediosPorEspecialidad[2]:F2}",
                        $"Neu: {promediosPorEspecialidad[3]:F2}"
                    },
                    "Evaluación por área");

                // Encontrar el turno con mejor y peor evaluación
                var turnosConDatos = promediosPorTurno.Where(x => x > 0).ToArray();
                if (turnosConDatos.Length > 0)
                {
                    int mejorTurno = 0;
                    double maxTurno = 0;
                    int peorTurno = 0;
                    double minTurno = double.MaxValue;
                    
                    for (int i = 0; i < promediosPorTurno.Length; i++)
                    {
                        if (promediosPorTurno[i] > maxTurno)
                        {
                            maxTurno = promediosPorTurno[i];
                            mejorTurno = i + 1;
                        }
                        
                        if (promediosPorTurno[i] > 0 && promediosPorTurno[i] < minTurno)
                        {
                            minTurno = promediosPorTurno[i];
                            peorTurno = i + 1;
                        }
                    }

                    AgregarFilaResultado("Mejor Evaluado",
                        new string[] {
                            mejorTurno == 1 ? "MEJOR" : promediosPorTurno[0] > 0 ? promediosPorTurno[0].ToString("F2") : "N/A",
                            mejorTurno == 2 ? "MEJOR" : promediosPorTurno[1] > 0 ? promediosPorTurno[1].ToString("F2") : "N/A",
                            mejorTurno == 3 ? "MEJOR" : promediosPorTurno[2] > 0 ? promediosPorTurno[2].ToString("F2") : "N/A",
                            mejorTurno == 4 ? "MEJOR" : promediosPorTurno[3] > 0 ? promediosPorTurno[3].ToString("F2") : "N/A"
                        },
                        $"Turno {mejorTurno} ({maxTurno:F2} pts)");

                    AgregarFilaResultado("Peor Evaluado",
                        new string[] {
                            peorTurno == 1 ? "MENOR" : promediosPorTurno[0] > 0 ? promediosPorTurno[0].ToString("F2") : "N/A",
                            peorTurno == 2 ? "MENOR" : promediosPorTurno[1] > 0 ? promediosPorTurno[1].ToString("F2") : "N/A",
                            peorTurno == 3 ? "MENOR" : promediosPorTurno[2] > 0 ? promediosPorTurno[2].ToString("F2") : "N/A",
                            peorTurno == 4 ? "MENOR" : promediosPorTurno[3] > 0 ? promediosPorTurno[3].ToString("F2") : "N/A"
                        },
                        $"Turno {peorTurno} ({minTurno:F2} pts)");

                    // Análisis de especialidad mejor evaluada
                    int mejorEspecialidad = 0;
                    double maxPromedio = 0;
                    for (int i = 0; i < promediosPorEspecialidad.Length; i++)
                    {
                        if (promediosPorEspecialidad[i] > maxPromedio)
                        {
                            maxPromedio = promediosPorEspecialidad[i];
                            mejorEspecialidad = i;
                        }
                    }
                    AgregarFilaResultado("Especialidad Mejor Evaluada",
                        new string[] { "—", "—", "—", "—" },
                        $"{especialidades[mejorEspecialidad]} ({maxPromedio:F2} pts)");

                    // Recomendación
                    string recomendacion = GenerarRecomendacion(promediosPorTurno, promediosPorEspecialidad, mejorTurno, peorTurno);
                    AgregarFilaResultado("RECOMENDACIÓN",
                        new string[] { ">>>", "MEJORAR", "SERVICIO", "<<<" },
                        recomendacion);

                    // Actualizar el label de resultados
                    lblResultados.Text = "Resultados del análisis - Evaluación completada";
                    lblResultados.ForeColor = Color.FromArgb(76, 175, 80);

                    // Resaltar la fila de recomendación
                    if (dgvResultados.Rows.Count > 0)
                    {
                        var ultimaFila = dgvResultados.Rows[dgvResultados.Rows.Count - 1];
                        ultimaFila.DefaultCellStyle.BackColor = Color.FromArgb(255, 249, 196);
                        ultimaFila.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en el cálculo: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgregarFilaResultado(string metrica, string[] valores, string resultado)
        {
            var fila = new object[6];
            fila[0] = metrica;

            // Asegurar que tenemos exactamente 4 valores para los turnos
            for (int i = 0; i < 4; i++)
            {
                fila[i + 1] = i < valores.Length ? valores[i] : "—";
            }

            fila[5] = resultado;
            dgvResultados.Rows.Add(fila);
        }

        private string GenerarRecomendacion(double[] promediosPorTurno, double[] promediosPorEspecialidad, int mejorTurno, int peorTurno)
        {
            var promediosValidos = promediosPorTurno.Where(x => x > 0).ToArray();
            if (promediosValidos.Length == 0) return "Insuficientes datos para generar recomendación";

            var promedioGeneral = promediosValidos.Average();

            if (promedioGeneral >= 4.5)
            {
                return "EXCELENTE: Mantener estándares actuales de calidad";
            }
            else if (promedioGeneral >= 4.0)
            {
                return "BUENO: Implementar mejores prácticas del mejor turno";
            }
            else if (promedioGeneral >= 3.5)
            {
                return $"REGULAR: Capacitación urgente en Turno {peorTurno}";
            }
            else
            {
                // Encontrar la especialidad con menor evaluación
                int especialidadMenorEvaluada = 0;
                double minEspecialidad = double.MaxValue;
                
                for (int i = 0; i < promediosPorEspecialidad.Length; i++)
                {
                    if (promediosPorEspecialidad[i] > 0 && promediosPorEspecialidad[i] < minEspecialidad)
                    {
                        minEspecialidad = promediosPorEspecialidad[i];
                        especialidadMenorEvaluada = i;
                    }
                }
                
                return $"CRÍTICO: Intervención inmediata en {especialidades[especialidadMenorEvaluada]}";
            }
        }

        private void dgvTurnos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}