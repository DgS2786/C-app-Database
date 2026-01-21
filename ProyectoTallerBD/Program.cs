using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProyectoTallerBD
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>

        public static fmLoggin logg;
        public static string user = "";
        public static string password = "";
        public static int valido = 0;
        public static int mensaje = 0;
        public static int mensaje2 = 0;
        public static int OpEmpleado = 0;
        public static int OpDepartamento = 0;
        public static int OpPuesto = 0;
        public static int idBorrar = 0;
        public static int opcConsulta = 0;
        public static bool cambioFin = false;
        public static bool cambioSal = false;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(logg = new fmLoggin());
            
            
        }
    }
}
