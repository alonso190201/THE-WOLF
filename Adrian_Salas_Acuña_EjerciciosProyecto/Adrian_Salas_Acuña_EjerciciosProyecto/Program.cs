using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Adrian_Salas_Acuña_EjerciciosProyecto
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Puedes descomentar la línea que desees ejecutar
            // Application.Run(new Ejercicio6()); // Ejecutar el formulario Ejercicio6
            // Application.Run(new Ejercicio7()); // Ejecutar el formulario Ejercicio7
            // Application.Run(new Ejercicio10()); // Ejecutar el formulario Ejercicio10
            // Application.Run(new Ejercicio9()); // Ejecutar el formulario Ejercicio9
            Application.Run(new Ejercicio8()); // Ejecutar el formulario Ejercicio8
        }
    }
}
