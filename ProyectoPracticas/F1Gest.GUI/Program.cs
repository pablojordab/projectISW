using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using F1Gest.Persistence;
using F1Gest.Services;

namespace F1Gest.GUI
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
           IF1GestService service = new F1GestService(new EntityFrameworkDAL(new F1GestDbContext()));
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            //Application.Run(new F1GestApp(service);
            //crear app
        }
    }
}
