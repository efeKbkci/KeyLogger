using KeyLogger.adapters;
using KeyLogger.ports;
using KeyLogger.use_cases;
using System;
using System.Windows.Forms;

namespace KeyLogger
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Servislerin oluşturulması
            GlobalKeyCapturer keyCapturer = new();
            KeyProcessor keyProcessor = new();
            PlainTextKeyStorage keyStorage = new();
            LogBuffer logBuffer = new();

            // Use case'lerin oluşturulması
            LoggingManager LoggingManager = new(keyCapturer, keyProcessor, keyStorage, logBuffer);

            // Formun oluşturulması ve servislerin form ile entegrasyonu
            Form form = new Keylogger(LoggingManager);

            Application.Run(form);
        }
    }
}