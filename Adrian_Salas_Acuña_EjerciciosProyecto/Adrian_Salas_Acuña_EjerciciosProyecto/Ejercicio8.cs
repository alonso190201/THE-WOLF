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
    public partial class Ejercicio8 : Form
    {
        public class Niño
        {
            public string Nombre { get; set; }
            public int Edad { get; set; }
            public int Altura { get; set; }

            public override string ToString()
            {
                return $"{Nombre} - {Edad} años - {Altura} cm";
            }
        }

        private List<Niño> listaNiños = new List<Niño>();
        private Random random = new Random();

        // Arrays de sustos y dulces para selección aleatoria
        private string[] sustos = new string[] {
            "¡BUU!", "¡AAAH!", "¡FANTASMA!", "¡ZOMBIE!", "¡BRUJA!", 
            "¡ESQUELETO!", "¡MONSTRUO!", "¡VAMPIRO!", "¡HOMBRE LOBO!", "¡DEMONIO!"
        };

        private string[] dulces = new string[] {
            "Chocolate", "Caramelo", "Piruleta", "Gominola", "Chicle", 
            "Galleta", "Regaliz", "Nube", "Osito de goma", "Bombón"
        };

        public Ejercicio8()
        {
            InitializeComponent();
        }

        private void Ejercicio8_Load(object sender, EventArgs e)
        {
            ConfigurarUI();
        }

        private void ConfigurarUI()
        {
            // Configuración inicial de la interfaz
            rbTruco.Checked = true;
            ActualizarListaNiños();
        }

        private void ActualizarListaNiños()
        {
            lstNiños.Items.Clear();
            foreach (var niño in listaNiños)
            {
                lstNiños.Items.Add(niño);
            }
        }

        private void AgregarNiño()
        {
            // Validar campos
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar un nombre", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtNombre.Focus();
                return;
            }

            if (!int.TryParse(txtEdad.Text, out int edad) || edad <= 0)
            {
                MessageBox.Show("La edad debe ser un número entero positivo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEdad.Focus();
                return;
            }

            if (!int.TryParse(txtAltura.Text, out int altura) || altura <= 0)
            {
                MessageBox.Show("La altura debe ser un número entero positivo en centímetros", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAltura.Focus();
                return;
            }

            // Crear y agregar el niño a la lista
            Niño nuevoNiño = new Niño
            {
                Nombre = txtNombre.Text.Trim(),
                Edad = edad,
                Altura = altura
            };

            listaNiños.Add(nuevoNiño);
            ActualizarListaNiños();

            // Limpiar campos para el siguiente niño
            txtNombre.Clear();
            txtEdad.Clear();
            txtAltura.Clear();
            txtNombre.Focus();
        }

        private void CalcularResultado()
        {
            if (listaNiños.Count == 0)
            {
                MessageBox.Show("Debe agregar al menos un niño a la lista", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            StringBuilder resultado = new StringBuilder();

            if (rbTruco.Checked)
            {
                CalcularSustos(resultado);
            }
            else if (rbTrato.Checked)
            {
                CalcularDulces(resultado);
            }
            else
            {
                resultado.AppendLine("Error: Debe seleccionar Truco o Trato");
            }

            txtResultado.Text = resultado.ToString();
        }

        private void CalcularSustos(StringBuilder resultado)
        {
            resultado.AppendLine("🎃 RESULTADO - SUSTOS 👻");
            resultado.AppendLine("--------------------------");

            int totalSustos = 0;
            int totalAltura = 0;

            // Calcular sustos por cada niño
            foreach (var niño in listaNiños)
            {
                int sustosPorNombre = niño.Nombre.Length / 2;
                int sustosPorEdad = niño.Edad % 2 == 0 ? 2 : 0;
                
                resultado.AppendLine($"{niño.Nombre}:");
                resultado.AppendLine($"- Por nombre: {sustosPorNombre} sustos");
                resultado.AppendLine($"- Por edad: {sustosPorEdad} sustos");
                
                totalSustos += sustosPorNombre + sustosPorEdad;
                totalAltura += niño.Altura;
            }

            // Calcular sustos por altura total
            int sustosPorAltura = (totalAltura / 100) * 3;
            resultado.AppendLine($"\nPor altura total ({totalAltura} cm): {sustosPorAltura} sustos");
            
            totalSustos += sustosPorAltura;
            resultado.AppendLine($"\nTOTAL DE SUSTOS: {totalSustos}");
            resultado.AppendLine("--------------------------");

            // Generar sustos aleatorios
            resultado.AppendLine("\nSustos generados:");
            for (int i = 0; i < totalSustos; i++)
            {
                resultado.AppendLine($"- {sustos[random.Next(sustos.Length)]}");
            }
        }

        private void CalcularDulces(StringBuilder resultado)
        {
            resultado.AppendLine("🍬 RESULTADO - DULCES 🍭");
            resultado.AppendLine("--------------------------");

            int totalDulces = 0;

            // Calcular dulces por cada niño
            foreach (var niño in listaNiños)
            {
                int dulcesPorNombre = niño.Nombre.Length;
                int dulcesPorEdad = Math.Min(niño.Edad / 3, 10);
                int dulcesPorAltura = Math.Min(niño.Altura / 50 * 2, 6); // Máximo 6 dulces (150cm)
                
                resultado.AppendLine($"{niño.Nombre}:");
                resultado.AppendLine($"- Por nombre: {dulcesPorNombre} dulces");
                resultado.AppendLine($"- Por edad: {dulcesPorEdad} dulces");
                resultado.AppendLine($"- Por altura: {dulcesPorAltura} dulces");
                
                int dulcesNiño = dulcesPorNombre + dulcesPorEdad + dulcesPorAltura;
                resultado.AppendLine($"- Total para {niño.Nombre}: {dulcesNiño} dulces\n");
                
                totalDulces += dulcesNiño;
            }

            resultado.AppendLine($"TOTAL DE DULCES: {totalDulces}");
            resultado.AppendLine("--------------------------");

            // Generar dulces aleatorios
            resultado.AppendLine("\nDulces generados:");
            for (int i = 0; i < totalDulces; i++)
            {
                resultado.AppendLine($"- {dulces[random.Next(dulces.Length)]}");
            }
        }

        private void LimpiarTodo()
        {
            // Limpiar campos de entrada
            txtNombre.Clear();
            txtEdad.Clear();
            txtAltura.Clear();
            
            // Limpiar lista de niños
            listaNiños.Clear();
            ActualizarListaNiños();
            
            // Limpiar resultado
            txtResultado.Clear();
            
            // Restablecer opción predeterminada
            rbTruco.Checked = true;
            
            // Establecer foco en el primer campo
            txtNombre.Focus();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            AgregarNiño();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            CalcularResultado();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarTodo();
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}