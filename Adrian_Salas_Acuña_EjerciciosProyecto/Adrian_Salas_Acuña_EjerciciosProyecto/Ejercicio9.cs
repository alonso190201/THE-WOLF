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
    public partial class Ejercicio9 : Form
    {
        public Ejercicio9()
        {
            InitializeComponent();
        }

        private void Ejercicio9_Load(object sender, EventArgs e)
        {
            // Limpiar la lista de resultados al cargar el formulario
            lstResultados.Items.Clear();
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            // Limpiar la lista antes de mostrar los resultados
            lstResultados.Items.Clear();
            
            // Actualizar la barra de progreso
            prgProgreso.Maximum = 100;
            prgProgreso.Value = 0;
            
            // Mostrar los números del 1 al 100 con las reglas de FizzBuzz
            for (int i = 1; i <= 100; i++)
            {
                string resultado = "";
                
                // Verificar si es múltiplo de 7 y 3 a la vez
                if (i % 7 == 0 && i % 3 == 0)
                {
                    resultado = "fizzbuzz";
                }
                // Verificar si es múltiplo de 7
                else if (i % 7 == 0)
                {
                    resultado = "fizz";
                }
                // Verificar si es múltiplo de 3
                else if (i % 3 == 0)
                {
                    resultado = "buzz";
                }
                // Si no es múltiplo de ninguno, mostrar el número
                else
                {
                    resultado = i.ToString();
                }
                
                // Agregar el resultado a la lista
                lstResultados.Items.Add($"{i}: {resultado}");
                
                // Actualizar la barra de progreso
                prgProgreso.Value = i;
                
                // Actualizar la interfaz para que se vea el progreso
                Application.DoEvents();
            }
            
            // Mostrar mensaje de finalización
            lblEstado.Text = "Proceso completado";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar la lista de resultados
            lstResultados.Items.Clear();
            
            // Reiniciar la barra de progreso
            prgProgreso.Value = 0;
            
            // Actualizar el estado
            lblEstado.Text = "Listo para iniciar";
        }

        private void lstResultados_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}