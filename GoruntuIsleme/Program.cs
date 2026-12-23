namespace GoruntuIsleme
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Tüm ekran ölçeklemelerinde (%100-%200, 4K) sabit 96-DPI GDI ölçeklemesi kullan
            System.Windows.Forms.Application.SetHighDpiMode(System.Windows.Forms.HighDpiMode.DpiUnawareGdiScaled);
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}