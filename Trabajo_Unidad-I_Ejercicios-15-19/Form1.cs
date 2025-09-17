using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabajo_Unidad_I_Ejercicios_15_19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnContar_Click(object sender, EventArgs e)
        {
            try
            {
                // Obtener el texto del TextBox principal
                string texto = txtTexto.Text.Trim();

                // Obtener las palabras a buscar del TextBox de palabras
                string palabrasBuscar = txtPalabrasBuscar.Text.Trim();

                // Validar que haya texto y palabras para buscar
                if (string.IsNullOrEmpty(texto))
                {
                    MessageBox.Show("Por favor ingrese el texto a analizar.", "Advertencia",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(palabrasBuscar))
                {
                    MessageBox.Show("Por favor ingrese las palabras a buscar.", "Advertencia",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Limpiar resultados anteriores
                txtResultados.Clear();

                // Dividir las palabras a buscar por líneas
                string[] palabras = palabrasBuscar.Split(new char[] { '\r', '\n' },
                                                       StringSplitOptions.RemoveEmptyEntries);

                // Contar ocurrencias para cada palabra
                foreach (string palabra in palabras)
                {
                    string palabraLimpia = palabra.Trim();
                    if (!string.IsNullOrEmpty(palabraLimpia))
                    {
                        int ocurrencias = ContarOcurrencias(texto, palabraLimpia);

                        // Mostrar resultado
                        string resultado = $"{palabraLimpia} => {ocurrencias} " +
                                         (ocurrencias == 1 ? "ocurrencia" : "ocurrencias");
                        txtResultados.AppendText(resultado + Environment.NewLine);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar el texto: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private int ContarOcurrencias(string texto, string palabra)
        {
            // Convertir a minúsculas para búsqueda insensible a mayúsculas
            string textoMinuscula = texto.ToLower();
            string palabraMinuscula = palabra.ToLower();

            // Usar expresión regular para buscar palabras completas
            // \b marca límites de palabra
            string patron = @"\b" + Regex.Escape(palabraMinuscula) + @"\b";

            // Contar coincidencias
            MatchCollection coincidencias = Regex.Matches(textoMinuscula, patron);

            return coincidencias.Count;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar todos los campos
            txtTexto.Clear();
            txtPalabrasBuscar.Clear();
            txtResultados.Clear();

            // Enfocar el primer TextBox
            txtTexto.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Configurar texto de ejemplo (opcional)
            txtTexto.Text = "No era el hombre mas honesto ni el mas piadoso, pero era un hombre valiente.\r\n\r\n" +
                           "Se llamaba Diego Alatriste y Tenorio, y había luchado como soldado de los tercios viejos en las guerras de Flandes.";

            txtPalabrasBuscar.Text = "no\r\njava\r\nPIADOSO\r\nel";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnEjercicio16_Click(object sender, EventArgs e)
        {
            FrmEjercicio16 frm = new FrmEjercicio16();
            frm.ShowDialog();
        }
    }
}
