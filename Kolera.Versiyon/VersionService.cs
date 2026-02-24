using System;
using System.IO;
using System.Reflection;
using System.Xml;

namespace Kolera.Versiyon
{
    public static class VersionService
    {

        private static string FilePath =>
            Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Version.xml");


        public static void Save()
        {
            try
            {
                XmlDocument doc =
                    new XmlDocument();

                XmlElement root =
                    doc.CreateElement("VersionBilgi");

                doc.AppendChild(root);


                XmlElement program =
                    doc.CreateElement("Program");

                program.InnerText =
                    "Kolera MTSK";

                root.AppendChild(program);


                XmlElement version =
                    doc.CreateElement("Version");

                version.InnerText =
                    Assembly.GetEntryAssembly()
                    .GetName()
                    .Version
                    .ToString();

                root.AppendChild(version);


                XmlElement tarih =
                    doc.CreateElement("Tarih");

                tarih.InnerText =
                    DateTime.Now
                    .ToString("dd.MM.yyyy HH:mm");

                root.AppendChild(tarih);


                doc.Save(FilePath);

            }
            catch
            {

            }
        }


        public static string GetVersion()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return "0.0.0";

                XmlDocument doc =
                    new XmlDocument();

                doc.Load(FilePath);

                return doc
                .SelectSingleNode("//Version")
                .InnerText;
            }
            catch
            {
                return "0.0.0";
            }
        }
        public static bool VersionGecerliMi(string serverVersion)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(serverVersion))
                    return true;

                string localVersion = GetVersion();

                Version vLocal = new Version(localVersion);
                Version vServer = new Version(serverVersion);

                return vLocal >= vServer;
            }
            catch
            {
                return true;
            }
        }

    }
    }




