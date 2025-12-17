using System.Globalization;
using System.Xml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace FirstUIApp
{
    

    internal static class Program
    {
        

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static async Task Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Use the MainForm singleton instance so all singletons reference the same form
            var mainForm = MainForm.Instance;

            // Register singleton instances with the dispatcher
            Dispatcher.Instance.RegisterEventHandler(Aplication.Instance, CurrencyTransferEventHandler.Instance);

            Application.Run(mainForm);
        }
    }
}