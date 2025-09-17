using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Adrian_Salas_Acuña_EjerciciosProyecto
{
    public partial class Ejercicio7 : Form
    {
        private int contadorVocales = 0;
        private bool esVocalesPares = true;
        private bool palabraAnalizada = false;
        private string palabraActual = "";

        public Ejercicio7()
        {
            InitializeComponent();
        }

        private void Ejercicio7_Load(object sender, EventArgs e)
        {
            InicializarInterfaz();
        }

        private void InicializarInterfaz()
        {
            // Configurar estado inicial
            btnProcesar.Enabled = false;
            txtSegundaEntrada.Visible = false;
            lblSegundaEntrada.Visible = false;
            txtResultado.Clear();
            txtHistorial.Clear();

            // Agregar instrucciones al historial
            AgregarAlHistorial("=== SISTEMA INICIADO ===");
            AgregarAlHistorial("INSTRUCCIONES:");
            AgregarAlHistorial("1. Ingrese una palabra y presione 'ANALIZAR PALABRA'");
            AgregarAlHistorial("2. Si las vocales son PARES: ingresará una frase para convertir a mayúsculas");
            AgregarAlHistorial("3. Si las vocales son IMPARES: ingresará una palabra para medir su longitud");
            AgregarAlHistorial("4. Puede repetir el proceso las veces que desee");
            AgregarAlHistorial("");
        }

        private void TxtPalabra_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo letras, espacios y teclas de control
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }

            // Si presiona Enter, analizar automáticamente
            if (e.KeyChar == (char)Keys.Enter)
            {
                BtnAnalizar_Click(sender, e);
            }
        }

        private void BtnAnalizar_Click(object sender, EventArgs e)
        {
            string palabra = txtPalabra.Text.Trim();

            if (string.IsNullOrEmpty(palabra))
            {
                MessageBox.Show("Por favor, ingrese una palabra para analizar.",
                    "Entrada vacía", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPalabra.Focus();
                return;
            }

            palabraActual = palabra;
            contadorVocales = ContarVocales(palabra);
            esVocalesPares = (contadorVocales % 2 == 0);
            palabraAnalizada = true;

            // Actualizar información de vocales
            ActualizarInfoVocales();

            // Configurar la segunda entrada según el tipo de vocales
            ConfigurarSegundaEntrada();

            // Agregar al historial
            AgregarAlHistorial($"PALABRA ANALIZADA: '{palabra}'");
            AgregarAlHistorial($"Vocales encontradas: {contadorVocales} ({(esVocalesPares ? "PARES" : "IMPARES")})");
            AgregarAlHistorial($"Vocales detectadas: {ObtenerVocalesEncontradas(palabra)}");
            AgregarAlHistorial("");

            // Habilitar el botón de procesar
            btnProcesar.Enabled = true;
            txtSegundaEntrada.Focus();
        }

        private void BtnProcesar_Click(object sender, EventArgs e)
        {
            if (!palabraAnalizada)
            {
                MessageBox.Show("Debe analizar una palabra primero.",
                    "Proceso incompleto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string segundaEntrada = txtSegundaEntrada.Text.Trim();

            if (string.IsNullOrEmpty(segundaEntrada))
            {
                MessageBox.Show($"Por favor, ingrese {(esVocalesPares ? "una frase" : "una palabra")} para procesar.",
                    "Entrada vacía", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSegundaEntrada.Focus();
                return;
            }

            string resultado = "";

            if (esVocalesPares)
            {
                // Convertir frase a mayúsculas
                resultado = segundaEntrada.ToUpper();
                txtResultado.Text = resultado;

                AgregarAlHistorial("PROCESO: Conversión a mayúsculas (vocales pares)");
                AgregarAlHistorial($"Frase original: '{segundaEntrada}'");
                AgregarAlHistorial($"Frase en mayúsculas: '{resultado}'");
            }
            else
            {
                // Calcular longitud de la palabra
                int longitud = segundaEntrada.Length;
                resultado = $"La palabra '{segundaEntrada}' tiene {longitud} caracteres";
                txtResultado.Text = resultado;

                AgregarAlHistorial("PROCESO: Cálculo de longitud (vocales impares)");
                AgregarAlHistorial($"Palabra ingresada: '{segundaEntrada}'");
                AgregarAlHistorial($"Longitud calculada: {longitud} caracteres");
            }

            AgregarAlHistorial($"RESULTADO: {resultado}");
            AgregarAlHistorial("");

            // Mostrar mensaje de éxito
            MessageBox.Show($"Proceso completado exitosamente!\n\nResultado: {resultado}",
                "Proceso Completado", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Preparar para nueva entrada
            PrepararNuevaEntrada();
        }

        private void BtnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarTodo();
        }

        private int ContarVocales(string texto)
        {
            string vocales = "aeiouAEIOU";
            return texto.Count(c => vocales.Contains(c));
        }

        private string ObtenerVocalesEncontradas(string texto)
        {
            string vocales = "aeiouAEIOU";
            var vocalesEncontradas = texto.Where(c => vocales.Contains(c))
                                          .Select(c => c.ToString().ToLower())
                                          .Distinct()
                                          .OrderBy(v => v);

            return vocalesEncontradas.Any() ? string.Join(", ", vocalesEncontradas) : "ninguna";
        }

        private void ActualizarInfoVocales()
        {
            string tipoVocales = esVocalesPares ? "PARES" : "IMPARES";
            Color colorTipo = esVocalesPares ? Color.FromArgb(40, 167, 69) : Color.FromArgb(220, 53, 69);

            lblConteoVocales.Text = $"Vocales: {contadorVocales}";
            lblTipoVocales.Text = $"Tipo: {tipoVocales}";
            lblTipoVocales.ForeColor = colorTipo;
        }

        private void ConfigurarSegundaEntrada()
        {
            txtSegundaEntrada.Clear();
            txtSegundaEntrada.Visible = true;
            lblSegundaEntrada.Visible = true;

            if (esVocalesPares)
            {
                lblSegundaEntrada.Text = "Ingrese una frase para convertir a mayúsculas:";
            }
            else
            {
                lblSegundaEntrada.Text = "Ingrese una palabra para calcular su longitud:";
            }
        }

        private void AgregarAlHistorial(string texto)
        {
            txtHistorial.AppendText(texto + Environment.NewLine);
            txtHistorial.ScrollToCaret();
        }

        private void PrepararNuevaEntrada()
        {
            palabraAnalizada = false;
            txtPalabra.Clear();
            txtPalabra.Focus();
            btnProcesar.Enabled = false;
            txtSegundaEntrada.Visible = false;
            lblSegundaEntrada.Visible = false;
        }

        private void LimpiarTodo()
        {
            txtPalabra.Clear();
            txtSegundaEntrada.Clear();
            txtResultado.Clear();
            txtHistorial.Clear();
            palabraAnalizada = false;
            contadorVocales = 0;
            palabraActual = "";
            btnProcesar.Enabled = false;
            txtSegundaEntrada.Visible = false;
            lblSegundaEntrada.Visible = false;
            lblConteoVocales.Text = "Vocales: 0";
            lblTipoVocales.Text = "Tipo: -";
            lblTipoVocales.ForeColor = Color.Black;

            InicializarInterfaz();
            txtPalabra.Focus();
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}