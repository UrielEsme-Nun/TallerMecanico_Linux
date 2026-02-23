using TallerMecanico.Forms;

namespace TallerMecanico
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal de la aplicación.
        /// Inicializa la configuración y abre el formulario principal.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // Se abre el formulario de Servicios como pantalla principal
            Application.Run(new FrmServicios());
        }
    }
}