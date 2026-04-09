using CapaPresentacion;
/**
 * FECHA: 21/06/2025
 * VERSION: 2.0
 * PROGRAMACION ORIENTADA A EVENTOS
 * 
 * 
 */
namespace proyecto_veterinaria.CapaPresentacion
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            ApplicationConfiguration.Initialize();
            Application.Run(new frmComputadora());
        }
    }
}