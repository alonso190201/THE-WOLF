using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabajo_Unidad_I_Ejercicios_15_19
{
    public partial class FrmEjercicio17 : Form
    {
        private int[,] matriz;
        private TextBox[,] textBoxMatrix;
        private int filas, columnas;
        private Panel panelMatriz;
        public FrmEjercicio17()
        {
            InitializeComponent();
        }

        private void btnCrearMatriz_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar entrada de filas y columnas
                if (!int.TryParse(txtFilas.Text, out filas) || filas <= 0)
                {
                    MessageBox.Show("Por favor ingrese un número válido de filas (mayor a 0).",
                                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFilas.Focus();
                    return;
                }

                if (!int.TryParse(txtColumnas.Text, out columnas) || columnas <= 0)
                {
                    MessageBox.Show("Por favor ingrese un número válido de columnas (mayor a 0).",
                                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtColumnas.Focus();
                    return;
                }

                // Validar tamaño máximo para evitar problemas de renderizado
                if (filas > 10 || columnas > 10)
                {
                    MessageBox.Show("El tamaño máximo permitido es 10x10.",
                                   "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Crear la matriz y la interfaz
                CrearMatriz();
                CrearInterfazMatriz();

                // Habilitar controles
                btnLlenarMatriz.Enabled = true;
                btnBuscarNumero.Enabled = true;
                btnLimpiarBusqueda.Enabled = true;
                txtNumeroBuscar.Enabled = true;

                lblEstado.Text = $"Matriz {filas}x{columnas} creada. Ingrese los números.";
                lblEstado.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear la matriz: {ex.Message}",
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CrearMatriz()
        {
            // Inicializar la matriz de datos y la matriz de TextBox
            matriz = new int[filas, columnas];
            textBoxMatrix = new TextBox[filas, columnas];
        }

        private void TxtCelda_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números, signo negativo y teclas de control
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '-')
            {
                e.Handled = true;
            }

            // Permitir signo negativo solo al inicio
            if (e.KeyChar == '-')
            {
                TextBox txt = (TextBox)sender;
                if (txt.SelectionStart != 0)
                {
                    e.Handled = true;
                }
            }
        }

        private void TxtCelda_Leave(object sender, EventArgs e)
        {
            // Actualizar la matriz cuando se salga del TextBox
            TextBox txt = (TextBox)sender;
            Point coordenadas = (Point)txt.Tag;
            int fila = coordenadas.X;
            int columna = coordenadas.Y;

            if (int.TryParse(txt.Text, out int valor))
            {
                matriz[fila, columna] = valor;
            }
            else
            {
                txt.Text = "0";
                matriz[fila, columna] = 0;
            }
        }

        private void btnLlenarMatriz_Click(object sender, EventArgs e)
        {
            // Llenar automáticamente con números aleatorios
            Random random = new Random();

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    int numeroAleatorio = random.Next(-50, 101); // Números entre -50 y 100
                    matriz[i, j] = numeroAleatorio;
                    textBoxMatrix[i, j].Text = numeroAleatorio.ToString();
                    textBoxMatrix[i, j].BackColor = Color.White;
                }
            }

            lblEstado.Text = "Matriz llenada con números aleatorios.";
            lblEstado.ForeColor = Color.Blue;
        }

        private void btnBuscarNumero_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar número a buscar
                if (!int.TryParse(txtNumeroBuscar.Text, out int numeroBuscar))
                {
                    MessageBox.Show("Por favor ingrese un número válido para buscar.",
                                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNumeroBuscar.Focus();
                    return;
                }

                // Primero limpiar búsqueda anterior
                LimpiarMarcado();

                // Buscar el número en la matriz
                int encontrados = 0;
                string posiciones = "";

                for (int i = 0; i < filas; i++)
                {
                    for (int j = 0; j < columnas; j++)
                    {
                        if (matriz[i, j] == numeroBuscar)
                        {
                            // Marcar la celda encontrada
                            textBoxMatrix[i, j].BackColor = Color.Yellow;
                            textBoxMatrix[i, j].Font = new Font("Arial", 10, FontStyle.Bold);
                            encontrados++;
                            posiciones += $"({i + 1},{j + 1}) ";
                        }
                    }
                }

                // Mostrar resultados
                if (encontrados > 0)
                {
                    lblEstado.Text = $"Número {numeroBuscar} encontrado {encontrados} vez(es) en: {posiciones}";
                    lblEstado.ForeColor = Color.Green;

                    MessageBox.Show($"El número {numeroBuscar} fue encontrado {encontrados} vez(es)\n" +
                                   $"En las posiciones: {posiciones}\n\n" +
                                   $"Las celdas han sido marcadas en amarillo.",
                                   "Búsqueda Completada",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Information);
                }
                else
                {
                    lblEstado.Text = $"El número {numeroBuscar} no se encontró en la matriz.";
                    lblEstado.ForeColor = Color.Red;

                    MessageBox.Show($"El número {numeroBuscar} no se encontró en la matriz.",
                                   "Número No Encontrado",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error durante la búsqueda: {ex.Message}",
                               "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            LimpiarMarcado();
            txtNumeroBuscar.Clear();
            lblEstado.Text = "Búsqueda limpiada. Listo para nueva búsqueda.";
            lblEstado.ForeColor = Color.Black;
        }

        private void LimpiarMarcado()
        {
            if (textBoxMatrix != null)
            {
                for (int i = 0; i < filas; i++)
                {
                    for (int j = 0; j < columnas; j++)
                    {
                        textBoxMatrix[i, j].BackColor = Color.White;
                        textBoxMatrix[i, j].Font = new Font("Arial", 10, FontStyle.Regular);
                    }
                }
            }
        }

        private void btnMostrarMatriz_Click(object sender, EventArgs e)
        {
            if (matriz == null)
            {
                MessageBox.Show("Primero debe crear una matriz.",
                               "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Actualizar matriz con valores actuales de los TextBox
            ActualizarMatrizDesdeTxt();

            // Crear representación de la matriz
            string matrizTexto = $"MATRIZ {filas}x{columnas}:\n\n";

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    matrizTexto += matriz[i, j].ToString().PadLeft(6);
                }
                matrizTexto += "\n";
            }

            MessageBox.Show(matrizTexto, "Matriz Actual",
                           MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ActualizarMatrizDesdeTxt()
        {
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    if (int.TryParse(textBoxMatrix[i, j].Text, out int valor))
                    {
                        matriz[i, j] = valor;
                    }
                    else
                    {
                        matriz[i, j] = 0;
                        textBoxMatrix[i, j].Text = "0";
                    }
                }
            }
        }

        private void FrmEjercicio17_Load(object sender, EventArgs e)
        {
            // Configuración inicial del formulario
            this.Text = "Matriz con Búsqueda de Números";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Deshabilitar controles hasta crear matriz
            btnLlenarMatriz.Enabled = false;
            btnBuscarNumero.Enabled = false;
            btnLimpiarBusqueda.Enabled = false;
            txtNumeroBuscar.Enabled = false;

            lblEstado.Text = "Ingrese las dimensiones de la matriz y haga clic en 'Crear Matriz'.";
            lblEstado.ForeColor = Color.Black;

            // Valores por defecto
            txtFilas.Text = "3";
            txtColumnas.Text = "3";
        }

        private void btnEjercicio18_Click(object sender, EventArgs e)
        {
            FrmEjercicio18 frm = new FrmEjercicio18();
            frm.ShowDialog();
        }

        private void CrearInterfazMatriz()
        {
            // Limpiar panel anterior si existe
            if (panelMatriz != null)
            {
                this.Controls.Remove(panelMatriz);
                panelMatriz.Dispose();
            }

            // Crear nuevo panel para la matriz
            panelMatriz = new Panel();
            panelMatriz.Size = new Size(columnas * 80 + 20, filas * 40 + 20);
            panelMatriz.Location = new Point(20, 150);
            panelMatriz.BorderStyle = BorderStyle.FixedSingle;
            panelMatriz.BackColor = Color.LightGray;
            this.Controls.Add(panelMatriz);

            // Crear TextBoxes para cada celda de la matriz
            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    TextBox txtCelda = new TextBox();
                    txtCelda.Size = new Size(70, 30);
                    txtCelda.Location = new Point(j * 80 + 10, i * 40 + 10);
                    txtCelda.Text = "0";
                    txtCelda.TextAlign = HorizontalAlignment.Center;
                    txtCelda.Font = new Font("Arial", 10, FontStyle.Bold);
                    txtCelda.Tag = new Point(i, j); // Guardar coordenadas
                    txtCelda.KeyPress += TxtCelda_KeyPress;
                    txtCelda.Leave += TxtCelda_Leave;

                    textBoxMatrix[i, j] = txtCelda;
                    panelMatriz.Controls.Add(txtCelda);
                }
            }

            // Ajustar tamaño del formulario si es necesario
            int anchoMinimo = panelMatriz.Right + 40;
            int altoMinimo = panelMatriz.Bottom + 100;

            if (this.Width < anchoMinimo)
                this.Width = anchoMinimo;
            if (this.Height < altoMinimo)
                this.Height = altoMinimo;
        }
    }
}
