using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Adrian_Salas_Acuña_EjerciciosProyecto
{
    public partial class Ejercicio10 : Form
    {
        // Constantes
        private const int NUMERO_TRABAJADORES = 5;
        private const decimal PAGO_POR_HORA = 15.0m;

        // Arreglos para almacenar datos
        private decimal[] horasTrabajadas;
        private decimal[] pagosPorTrabajador;
        private int trabajadorActual;

        public Ejercicio10()
        {
            InitializeComponent();
        }

        private void Ejercicio10_Load(object sender, EventArgs e)
        {
            InicializarDatos();
            ActualizarInterfaz();
        }

        private void InicializarDatos()
        {
            // Inicializar arreglos
            horasTrabajadas = new decimal[NUMERO_TRABAJADORES];
            pagosPorTrabajador = new decimal[NUMERO_TRABAJADORES];
            trabajadorActual = 0;

            // Limpiar la interfaz
            txtHorasTrabajadas.Clear();
            lstResultados.Items.Clear();
            lblTotalPagar.Text = "Total a pagar: 0.00 soles";
            lblTrabajadorActual.Text = $"Trabajador 1 de {NUMERO_TRABAJADORES}";
            lblPagoHora.Text = $"Pago por hora: {PAGO_POR_HORA} soles";

            // Habilitar controles iniciales
            txtHorasTrabajadas.Enabled = true;
            btnRegistrar.Enabled = true;
            btnReiniciar.Enabled = true;
        }

        private void ActualizarInterfaz()
        {
            // Actualizar etiqueta de trabajador actual
            lblTrabajadorActual.Text = $"Trabajador {trabajadorActual + 1} de {NUMERO_TRABAJADORES}";

            // Actualizar progreso
            prgProgreso.Maximum = NUMERO_TRABAJADORES;
            prgProgreso.Value = trabajadorActual;

            // Actualizar estado de botones
            btnRegistrar.Enabled = trabajadorActual < NUMERO_TRABAJADORES;
            txtHorasTrabajadas.Enabled = trabajadorActual < NUMERO_TRABAJADORES;

            // Dar foco al textbox si aún hay trabajadores por registrar
            if (trabajadorActual < NUMERO_TRABAJADORES)
            {
                txtHorasTrabajadas.Focus();
                txtHorasTrabajadas.Clear();
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (ValidarEntrada())
            {
                // Obtener horas trabajadas
                decimal horas = decimal.Parse(txtHorasTrabajadas.Text);

                // Guardar datos
                horasTrabajadas[trabajadorActual] = horas;
                pagosPorTrabajador[trabajadorActual] = horas * PAGO_POR_HORA;

                // Agregar a la lista de resultados
                lstResultados.Items.Add($"Trabajador {trabajadorActual + 1}: {horas} horas - {pagosPorTrabajador[trabajadorActual]:C} soles");

                // Avanzar al siguiente trabajador
                trabajadorActual++;

                // Actualizar interfaz
                ActualizarInterfaz();

                // Si ya se registraron todos los trabajadores, mostrar el total
                if (trabajadorActual == NUMERO_TRABAJADORES)
                {
                    MostrarResultadoFinal();
                }
            }
        }

        private bool ValidarEntrada()
        {
            // Verificar que se haya ingresado un valor
            if (string.IsNullOrWhiteSpace(txtHorasTrabajadas.Text))
            {
                MostrarError("Debe ingresar la cantidad de horas trabajadas.");
                return false;
            }

            // Verificar que sea un número válido
            if (!decimal.TryParse(txtHorasTrabajadas.Text, out decimal horas))
            {
                MostrarError("Debe ingresar un valor numérico válido.");
                return false;
            }

            // Verificar que sea mayor que cero
            if (horas <= 0)
            {
                MostrarError("Las horas trabajadas deben ser mayores a cero.");
                return false;
            }

            return true;
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtHorasTrabajadas.Focus();
            txtHorasTrabajadas.SelectAll();
        }

        private void MostrarResultadoFinal()
        {
            // Calcular el total a pagar
            decimal totalPagar = pagosPorTrabajador.Sum();

            // Actualizar la etiqueta con el total
            lblTotalPagar.Text = $"Total a pagar: {totalPagar:C} soles";

            // Mostrar mensaje de finalización
            MessageBox.Show($"Se han registrado todos los trabajadores.\nTotal a pagar: {totalPagar:C} soles", 
                "Registro completado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            // Reiniciar todos los datos
            InicializarDatos();
            ActualizarInterfaz();
        }

        private void txtHorasTrabajadas_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo números, punto decimal y tecla de retroceso
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // Permitir solo un punto decimal
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }

            // Si se presiona Enter, simular clic en el botón Registrar
            if (e.KeyChar == (char)Keys.Enter && btnRegistrar.Enabled)
            {
                e.Handled = true;
                btnRegistrar_Click(sender, e);
            }
        }

        private void txtHorasTrabajadas_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}