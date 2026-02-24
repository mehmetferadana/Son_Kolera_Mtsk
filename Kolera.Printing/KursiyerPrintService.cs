using FastReport;
using FastReport.Export.PdfSimple;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

public class KursiyerPrintService : IKursiyerPrintService
{
    private string RaporYolu(string raporAdi)
    {
        return Path.Combine(
            Application.StartupPath,
            "Raporlar",
            raporAdi);
    }

    public void Preview(KursiyerPrintModel model, string raporAdi)
    {
        string pdfPath = PdfOlustur(model, raporAdi);

        Process.Start(new ProcessStartInfo
        {
            FileName = pdfPath,
            UseShellExecute = true
        });
    }

    public void Print(KursiyerPrintModel model, string raporAdi)
    {
        string pdfPath = PdfOlustur(model, raporAdi);

        Process.Start(new ProcessStartInfo
        {
            FileName = pdfPath,
            Verb = "print",
            UseShellExecute = true
        });
    }

    public void ExportPdf(KursiyerPrintModel model, string raporAdi, string dosyaYolu)
    {
        using (Report report = new Report())
        {
            report.Load(RaporYolu(raporAdi));

            // 🔥 Eski DB bağlantılarını temizle (ÇOK ÖNEMLİ)
            report.Dictionary.Connections.Clear();
            report.Dictionary.DataSources.Clear();

            var data = new List<KursiyerPrintModel> { model };

            report.RegisterData(data, "KURSIYER");
            report.GetDataSource("KURSIYER").Enabled = true;

            report.Prepare();

            using (PDFSimpleExport pdf = new PDFSimpleExport())
            {
                report.Export(pdf, dosyaYolu);
            }
        }
    }

    private string PdfOlustur(KursiyerPrintModel model, string raporAdi)
    {
        using (Report report = new Report())
        {
            report.Load(RaporYolu(raporAdi));

            // 🔥 Eski DB bağlantılarını temizle (ÇOK ÖNEMLİ)
            report.Dictionary.Connections.Clear();
            report.Dictionary.DataSources.Clear();

            var data = new List<KursiyerPrintModel> { model };

            report.RegisterData(data, "KURSIYER");
            report.GetDataSource("KURSIYER").Enabled = true;

            report.Prepare();

            string tempPdf = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid() + ".pdf");

            using (PDFSimpleExport pdf = new PDFSimpleExport())
            {
                report.Export(pdf, tempPdf);
            }

            return tempPdf;
        }
    }
}