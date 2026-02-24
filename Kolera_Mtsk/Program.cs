using Kolera.Baglanti;
using Kolera_Mtsk.Lisans;
using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace Kolera_Mtsk
{
    static class Program
    {
        private static readonly Mutex mutex =
            new Mutex(true, "KOLERA_MTSK_SINGLE_INSTANCE");

        [STAThread]
        static void Main()
        {
            if (!mutex.WaitOne(TimeSpan.Zero, true))
            {
                MessageBox.Show(
                    "Program zaten çalışıyor.",
                    "Kolera MTSK",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                Application.ThreadException += Application_ThreadException;
                AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

                Thread.CurrentThread.CurrentCulture = new CultureInfo("tr-TR");
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("tr-TR");

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);


                string aktifDbFile =
                    Path.Combine(
                    Application.StartupPath,
                    "aktifdb.txt");

                string secim = "LOCAL";

                if (File.Exists(aktifDbFile))
                    secim = File.ReadAllText(aktifDbFile).Trim();


                ServerAyarModel ayar = null;

                XmlBaglantiService xmlService =
                    new XmlBaglantiService();

                BaglantiTestService testService =
                    new BaglantiTestService();


                try
                {
                    // 🔴 Önce seçilen DB açılır
                    string xmlFileName =
                        secim == "SQL"
                        ? "baglantisql.xml"
                        : "baglanti.xml";

                    string xmlPath =
                        Path.Combine(
                        Application.StartupPath,
                        xmlFileName);

                    ayar =
                        xmlService.GetServerAyar(xmlPath);

                    testService.Test(
                        ayar.ConnectionString);
                }
                catch
                {
                    // 🔴 SQL hata verirse LOCAL açılır

                    string localXml =
                        Path.Combine(
                        Application.StartupPath,
                        "baglanti.xml");

                    ayar =
                        xmlService.GetServerAyar(localXml);

                    MessageBox.Show(
                        "SQL bağlantısı kurulamadı.\nLocal veritabanı açıldı.",
                        "Bilgi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }


                Application.Run(
                    new Kolera_Login(ayar));

            }
            catch (Exception ex)
            {
                LogYaz(ex);

                MessageBox.Show(
                    "Program başlatılırken hata oluştu:\n\n"
                    + ex.Message,
                    "HATA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        static void Application_ThreadException(
            object sender,
            ThreadExceptionEventArgs e)
        {
            LogYaz(e.Exception);

            MessageBox.Show(
                e.Exception.Message,
                "Hata");
        }


        static void CurrentDomain_UnhandledException(
            object sender,
            UnhandledExceptionEventArgs e)
        {
            Exception ex =
                e.ExceptionObject as Exception;

            LogYaz(ex);
        }


        static void LogYaz(Exception ex)
        {
            try
            {
                string logPath =
                    Path.Combine(
                    Application.StartupPath,
                    "HataLog.txt");

                File.AppendAllText(
                    logPath,

                    DateTime.Now.ToString()

                    + "\r\n"

                    + ex.ToString()

                    + "\r\n--------------------\r\n");
            }
            catch
            {
            }
        }
    }
}