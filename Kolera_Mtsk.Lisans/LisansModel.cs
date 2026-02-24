using System;

namespace Kolera_Mtsk.Lisans
{
    public class LisansModel
    {
        public string LisansKurum { get; set; }      // DB ve online lisansın kurum kodu
        public string LisansNo { get; set; }         // Lisans numarası
        public DateTime ValidUntil { get; set; }     // Lisans bitiş tarihi
        public string Durum { get; set; }            // Aktif, Demo, Offline
        public string ProgramAdi { get; set; }       // Opsiyonel, online lisans için
        public string Versiyon { get; set; }         // Opsiyonel, online lisans için

        // Lisansın geçerli olup olmadığını kolay kontrol etmek için helper property
        public bool IsAktif => Durum?.ToLower() == "aktif" && ValidUntil >= DateTime.Now;

        // Gösterim için tarih stringi
        public string ValidUntilStr => ValidUntil == DateTime.MinValue ? "-" : ValidUntil.ToString("dd.MM.yyyy");
    }
}