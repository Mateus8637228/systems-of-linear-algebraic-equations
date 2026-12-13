using System;
using System.Net;
using System.Windows.Forms;

namespace systems_of_linear_algebraic_equations
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Для работы с Google Таблицами по HTTPS на .NET Framework 4.7.2.
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
