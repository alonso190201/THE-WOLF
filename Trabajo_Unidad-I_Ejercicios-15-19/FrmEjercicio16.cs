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
    public partial class FrmEjercicio16 : Form
    {
        // Array bidimensional para representar los asientos (25 filas x 3 columnas)
        private bool[,] asientosOcupados;
        private Button[,] botonesAsientos;
        private const int FILAS = 25;
        private const int COLUMNAS = 3;
        private string[] columnasLetras = { "A", "B", "C" };

        // Variables para cambio de asiento
        private Button asientoSeleccionado = null;
        private bool modoCambio = false;

        public FrmEjercicio16()
        {
            InitializeComponent();
            InicializarAsientos();
            CrearInterfazAsientos();
        }

        private void InicializarAsientos()
        {
            // Inicializar el array de asientos (false = libre, true = ocupado)
            asientosOcupados = new bool[FILAS, COLUMNAS];
            botonesAsientos = new Button[FILAS, COLUMNAS];

            // Todos los asientos inician libres
            for (int fila = 0; fila < FILAS; fila++)
            {
                for (int columna = 0; columna < COLUMNAS; columna++)
                {
                    asientosOcupados[fila, columna] = false;
                }
            }
        }

        private void CrearInterfazAsientos()
        {
            // Panel para contener los asientos
            Panel panelAsientos = new Panel();
            panelAsientos.Size = new Size(200, 600);
            panelAsientos.Location = new Point(20, 50);
            panelAsientos.BorderStyle = BorderStyle.FixedSingle;
            panelAsientos.AutoScroll = true;
            this.Controls.Add(panelAsientos);

            // Crear botones para cada asiento
            for (int fila = 0; fila < FILAS; fila++)
            {
                for (int columna = 0; columna < COLUMNAS; columna++)
                {
                    Button btnAsiento = new Button();
                    btnAsiento.Size = new Size(50, 30);
                    btnAsiento.Location = new Point(columna * 55 + 10, fila * 35 + 10);
                    btnAsiento.Text = $"{fila + 1}{columnasLetras[columna]}";
                    btnAsiento.Tag = new Point(fila, columna); // Guardar coordenadas
                    btnAsiento.BackColor = Color.LightGreen; // Verde = libre
                    btnAsiento.Click += AsientoClick;

                    botonesAsientos[fila, columna] = btnAsiento;
                    panelAsientos.Controls.Add(btnAsiento);
                }
            }
        }

        private void AsientoClick(object sender, EventArgs e)
        {
            Button btnClickeado = (Button)sender;
            Point coordenadas = (Point)btnClickeado.Tag;
            int fila = coordenadas.X;
            int columna = coordenadas.Y;

            if (modoCambio)
            {
                // Modo cambio de asiento
                CambiarAsiento(btnClickeado, fila, columna);
            }
            else
            {
                // Modo normal: reservar/cancelar
                if (asientosOcupados[fila, columna])
                {
                    // Asiento ocupado - preguntar si cancelar
                    DialogResult resultado = MessageBox.Show(
                        $"El asiento {btnClickeado.Text} está ocupado.\n¿Desea cancelar la reserva?",
                        "Cancelar Reserva",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (resultado == DialogResult.Yes)
                    {
                        CancelarReserva(fila, columna);
                    }
                }
                else
                {
                    // Asiento libre - reservar
                    ReservarAsiento(fila, columna);
                }
            }

            ActualizarEstadisticas();
        }

        private void ReservarAsiento(int fila, int columna)
        {
            asientosOcupados[fila, columna] = true;
            botonesAsientos[fila, columna].BackColor = Color.Red; // Rojo = ocupado

            string asiento = $"{fila + 1}{columnasLetras[columna]}";
            MessageBox.Show($"Asiento {asiento} reservado exitosamente.",
                           "Reserva Confirmada",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Information);
        }

        private void CancelarReserva(int fila, int columna)
        {
            asientosOcupados[fila, columna] = false;
            botonesAsientos[fila, columna].BackColor = Color.LightGreen; // Verde = libre

            string asiento = $"{fila + 1}{columnasLetras[columna]}";
            MessageBox.Show($"Reserva del asiento {asiento} cancelada.",
                           "Reserva Cancelada",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Information);
        }

        private void CambiarAsiento(Button btnDestino, int filaDestino, int columnaDestino)
        {
            if (asientoSeleccionado == null)
            {
                // Primer clic - seleccionar asiento origen
                if (asientosOcupados[filaDestino, columnaDestino])
                {
                    asientoSeleccionado = btnDestino;
                    btnDestino.BackColor = Color.Yellow; // Amarillo = seleccionado
                    lblEstado.Text = "Asiento seleccionado. Haga clic en el asiento destino.";
                }
                else
                {
                    MessageBox.Show("Debe seleccionar un asiento ocupado para cambiar.",
                                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                // Segundo clic - asiento destino
                Point coordOrigen = (Point)asientoSeleccionado.Tag;
                int filaOrigen = coordOrigen.X;
                int columnaOrigen = coordOrigen.Y;

                if (asientosOcupados[filaDestino, columnaDestino])
                {
                    MessageBox.Show("El asiento destino ya está ocupado.",
                                   "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    // Realizar el cambio
                    asientosOcupados[filaOrigen, columnaOrigen] = false;
                    asientosOcupados[filaDestino, columnaDestino] = true;

                    asientoSeleccionado.BackColor = Color.LightGreen; // Liberar origen
                    btnDestino.BackColor = Color.Red; // Ocupar destino

                    string asientoOrigen = asientoSeleccionado.Text;
                    string asientoDestino = btnDestino.Text;

                    MessageBox.Show($"Cambio realizado: {asientoOrigen} → {asientoDestino}",
                                   "Cambio Exitoso",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Information);
                }

                // Resetear modo cambio
                asientoSeleccionado = null;
                modoCambio = false;
                btnCambiarAsiento.BackColor = SystemColors.Control;
                lblEstado.Text = "Listo para operar";
            }
        }

        private void btnReservarAsiento_Click(object sender, EventArgs e)
        {
            // Mostrar información sobre cómo reservar
            MessageBox.Show("Haga clic en un asiento VERDE (libre) para reservarlo.",
                           "Instrucciones - Reservar",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Information);
        }

        private void btnCancelarReserva_Click(object sender, EventArgs e)
        {
            // Mostrar información sobre cómo cancelar
            MessageBox.Show("Haga clic en un asiento ROJO (ocupado) para cancelar la reserva.",
                           "Instrucciones - Cancelar",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Information);
        }

        private void btnCambiarAsiento_Click(object sender, EventArgs e)
        {
            if (!modoCambio)
            {
                modoCambio = true;
                btnCambiarAsiento.BackColor = Color.Orange;
                lblEstado.Text = "Modo cambio activado. Seleccione el asiento a cambiar.";
                MessageBox.Show("Modo cambio activado.\n1. Haga clic en el asiento ocupado que desea cambiar\n2. Haga clic en el asiento libre destino",
                               "Modo Cambio",
                               MessageBoxButtons.OK,
                               MessageBoxIcon.Information);
            }
            else
            {
                // Cancelar modo cambio
                modoCambio = false;
                asientoSeleccionado = null;
                btnCambiarAsiento.BackColor = SystemColors.Control;
                lblEstado.Text = "Listo para operar";

                // Restaurar colores normales
                for (int fila = 0; fila < FILAS; fila++)
                {
                    for (int columna = 0; columna < COLUMNAS; columna++)
                    {
                        botonesAsientos[fila, columna].BackColor =
                            asientosOcupados[fila, columna] ? Color.Red : Color.LightGreen;
                    }
                }
            }
        }

        private void btnMostrarEstado_Click(object sender, EventArgs e)
        {
            ActualizarEstadisticas();

            string estado = $"ESTADO ACTUAL DEL AVIÓN:\n\n";
            estado += $"📊 Estadísticas:\n";
            estado += $"• Total de asientos: {FILAS * COLUMNAS}\n";
            estado += $"• Asientos ocupados: {lblOcupados.Text.Split(':')[1].Trim()}\n";
            estado += $"• Asientos libres: {lblLibres.Text.Split(':')[1].Trim()}\n\n";
            estado += $"🎨 Leyenda de colores:\n";
            estado += $"• Verde = Asiento libre\n";
            estado += $"• Rojo = Asiento ocupado\n";
            estado += $"• Amarillo = Asiento seleccionado para cambio";

            MessageBox.Show(estado, "Estado del Avión",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Information);
        }

        private void ActualizarEstadisticas()
        {
            int ocupados = 0;
            int libres = 0;

            for (int fila = 0; fila < FILAS; fila++)
            {
                for (int columna = 0; columna < COLUMNAS; columna++)
                {
                    if (asientosOcupados[fila, columna])
                        ocupados++;
                    else
                        libres++;
                }
            }

            lblOcupados.Text = $"Asientos ocupados: {ocupados}";
            lblLibres.Text = $"Asientos libres: {libres}";

            double porcentaje = ((double)ocupados / (FILAS * COLUMNAS)) * 100;
            lblPorcentaje.Text = $"Ocupación: {porcentaje:F1}%";
        }

        private void FrmEjercicio16_Load(object sender, EventArgs e)
        {
            // Configuración inicial del formulario
            this.Text = "Sistema de Reserva de Asientos - Avión";
            this.Size = new Size(800, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            ActualizarEstadisticas();
            lblEstado.Text = "Listo para operar";
        }

        private void btnEjercicio17_Click(object sender, EventArgs e)
        {
            FrmEjercicio17 frm = new FrmEjercicio17();
            frm.ShowDialog();
        }
    }
}
