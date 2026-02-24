public interface IKursiyerPrintService
{
    void Preview(KursiyerPrintModel model, string raporAdi);
    void Print(KursiyerPrintModel model, string raporAdi);
    void ExportPdf(KursiyerPrintModel model, string raporAdi, string dosyaYolu);
}