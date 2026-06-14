using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project_3
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Adding this part to launch Form_home first
            Form_Display displayForm = new Form_Display();
            //Form_Statrtup startupForm = new Form_Statrtup();
            Form_home homeForm = new Form_home();
            Application.Run(homeForm);
        }
    }
}