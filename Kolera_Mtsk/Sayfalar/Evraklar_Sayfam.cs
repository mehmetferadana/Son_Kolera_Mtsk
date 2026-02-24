using Kolera.Evrak.Models;
using Kolera.Evrak.Services;
using Kolera_Kursiyer;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static Kolera_Mtsk.Sayfalar.Tarama_Sayfam;

namespace Kolera_Mtsk.Sayfalar
{
    public partial class Evraklar_Sayfam : Form
    {
        private readonly Kursiyer_Model _kursiyerModel;
        private readonly KursiyerEvrakService _evrakService;

        private byte[] _imgOgr = null;
        private byte[] _imgSaglik = null;
        private byte[] _imgSavcilik = null;
        private byte[] _imgImza = null;
        private byte[] _imgSozlesme_On = null;
        private byte[] _imgSozlesme_Arka = null;

        public Evraklar_Sayfam(Kursiyer_Model kursiyer, KursiyerEvrakService evrakService)
        {
            InitializeComponent();

            _kursiyerModel = kursiyer;
            _evrakService = evrakService;

            this.Load += Evraklar_Sayfam_Load;

            // 🔹 Buton olayları
            Btn_1.Click += (s, e) => LoadImageToPictureBox(_imgOgr, Pic_Belgem);
            Btn_2.Click += (s, e) => LoadImageToPictureBox(_imgSaglik, Pic_Belgem);
            Btn_3.Click += (s, e) => LoadImageToPictureBox(_imgSavcilik, Pic_Belgem);
            Btn_4.Click += (s, e) => LoadImageToPictureBox(_imgImza, Pic_Belgem);
            Btn_Soz_On.Click += (s, e) => LoadImageToPictureBox(_imgSozlesme_On, Pic_Belgem);
            Btn_Soz_Arka.Click += (s, e) => LoadImageToPictureBox(_imgSozlesme_Arka, Pic_Belgem);

            // 🔹 Tarama butonları
            Btn_Tara_Ogrenim.Click += (s, e) => OpenTarama(1);
            Btn_Tara_Saglik.Click += (s, e) => OpenTarama(2);
            Btn_Tara_Savcilik.Click += (s, e) => OpenTarama(3);
            Btn_Tara_Imza.Click += (s, e) => OpenTarama(4);
            Btn_Tara_SozlesmeOn.Click += (s, e) => OpenTarama(5);
            Btn_Tara_SozlesmeArka.Click += (s, e) => OpenTarama(6);

            // 🔹 Kaydet
            Btn_Kaydet1.Click += Btn_Kaydet1_Click;
        }

        private void Evraklar_Sayfam_Load(object sender, EventArgs e)
        {
            if (_kursiyerModel == null)
            {
                MessageBox.Show("Kursiyer bilgisi alınamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            // 🔹 Ad-Soyad
            Lbl_Adsoyad.Text = (_kursiyerModel.ADI + " " + _kursiyerModel.SOYADI).ToUpper();

            // 🔹 Profil resmi
            if (_kursiyerModel.RESIM != null && _kursiyerModel.RESIM.Length > 0)
            {
                using (var ms = new MemoryStream(_kursiyerModel.RESIM))
                {
                    Tnk_RESIM_Kursiyer.Image = Image.FromStream(ms);
                }
            }

            // 🔹 Kursiyer evrakları
            var evrak = _evrakService.GetKursiyerEvrak(_kursiyerModel.ID);
            if (evrak == null) return;

            // 🔹 Checkbox
            Chk_1.Checked = evrak.EkskOgrBel;
            Chk_2.Checked = evrak.EkskSaglik;
            Chk_3.Checked = evrak.EkskSavcilik;
            Chk_4.Checked = evrak.EkskSozlesme;
            Chk_6.Checked = evrak.EkskImza;

            // 🔹 Text alanlar
            Cmb_OGR_BEL_TURU.Text = evrak.OgrBelgeTuru ?? "";
            Txt_OGR_BEL_VEREN_KURUM.Text = evrak.OgrBelgeVerenKurum ?? "";
            Txt_OGR_BEL_SAYISI.Text = evrak.OgrBelgeSayisi ?? "";

            Txt_SAG_RAPOR_BELGENO.Text = evrak.SaglikBelgeNo ?? "";
            Txt_SAG_RAPOR_VEREN_KURUM.Text = evrak.SaglikBelverenKurum ?? "";
            Txt_SAG_RAPOR_REFERANS.Text = evrak.SaglikBelReferans ?? "";

            Txt_SAVCILIK_BEL_NO.Text = evrak.SavcilikBelgeNo ?? "";
            Cmb_SAVCILIK_BEL_VEREN_KURUM.Text = evrak.SavcilikBelgeVerenKurum ?? "";

            // 🔹 Resimler
            _imgOgr = evrak.ImgOgrBel;
            _imgSaglik = evrak.ImgSaglik;
            _imgSavcilik = evrak.ImgSavcilik;
            _imgImza = evrak.ImgImza;
            _imgSozlesme_On = evrak.ImgSozlesme_On;
            _imgSozlesme_Arka = evrak.ImgSozlesme_Arka;

            // 🔹 Tarihler
            SetDate(Tnk_OGRNM_BELGE_TARIHI, evrak.OgrBelgeTarihi);
            SetDate(Tnk_SAG_RAPOR_TARIHI, evrak.SaglikBelgeTarihi);
            SetDate(Tnk_SAVCILIK_BEL_TARIHI, evrak.SavcilikBelgeTarihi);
            
        }

        private void SetDate(DateTimePicker picker, DateTime? value)
        {
            picker.ShowCheckBox = true;
            if (value.HasValue && value.Value >= picker.MinDate && value.Value <= picker.MaxDate)
            {
                picker.Value = value.Value;
                picker.Checked = true;
            }
            else
            {
                picker.Value = DateTime.Today;
                picker.Checked = false;
            }
        }

        private void LoadImageToPictureBox(byte[] data, PictureBox box)
        {
            if (data != null && data.Length > 0)
            {
                using (var ms = new MemoryStream(data))
                {
                    box.Image = Image.FromStream(ms);
                }
            }
            else
            {
                box.Image = null;
            }
        }

        private void Btn_Kaydet1_Click(object sender, EventArgs e)
        {
            if (_kursiyerModel == null) return;

            var evrak = new KursiyerEvrak_Model
            {
                ID_Kursiyer = _kursiyerModel.ID,
                EkskOgrBel = Chk_1.Checked,
                EkskSaglik = Chk_2.Checked,
                EkskSavcilik = Chk_3.Checked,
                EkskSozlesme = Chk_4.Checked,
                EkskImza = Chk_6.Checked,
                OgrBelgeTuru = string.IsNullOrWhiteSpace(Cmb_OGR_BEL_TURU.Text) ? null : Cmb_OGR_BEL_TURU.Text,
                OgrBelgeVerenKurum = string.IsNullOrWhiteSpace(Txt_OGR_BEL_VEREN_KURUM.Text) ? null : Txt_OGR_BEL_VEREN_KURUM.Text,
                OgrBelgeSayisi = string.IsNullOrWhiteSpace(Txt_OGR_BEL_SAYISI.Text) ? null : Txt_OGR_BEL_SAYISI.Text,
                SaglikBelgeNo = string.IsNullOrWhiteSpace(Txt_SAG_RAPOR_BELGENO.Text) ? null : Txt_SAG_RAPOR_BELGENO.Text,
                SaglikBelverenKurum = string.IsNullOrWhiteSpace(Txt_SAG_RAPOR_VEREN_KURUM.Text) ? null : Txt_SAG_RAPOR_VEREN_KURUM.Text,
                SaglikBelReferans = string.IsNullOrWhiteSpace(Txt_SAG_RAPOR_REFERANS.Text) ? null : Txt_SAG_RAPOR_REFERANS.Text,
                SavcilikBelgeNo = string.IsNullOrWhiteSpace(Txt_SAVCILIK_BEL_NO.Text) ? null : Txt_SAVCILIK_BEL_NO.Text,
                SavcilikBelgeVerenKurum = string.IsNullOrWhiteSpace(Cmb_SAVCILIK_BEL_VEREN_KURUM.Text) ? null : Cmb_SAVCILIK_BEL_VEREN_KURUM.Text,
                OgrBelgeTarihi = Tnk_OGRNM_BELGE_TARIHI.Checked ? (DateTime?)Tnk_OGRNM_BELGE_TARIHI.Value : null,
                SaglikBelgeTarihi = Tnk_SAG_RAPOR_TARIHI.Checked ? (DateTime?)Tnk_SAG_RAPOR_TARIHI.Value : null,
                SavcilikBelgeTarihi = Tnk_SAVCILIK_BEL_TARIHI.Checked ? (DateTime?)Tnk_SAVCILIK_BEL_TARIHI.Value : null,
                ImgOgrBel = _imgOgr,
                ImgSaglik = _imgSaglik,
                ImgSavcilik = _imgSavcilik,
                ImgImza = _imgImza,
                ImgSozlesme_On = _imgSozlesme_On,
                ImgSozlesme_Arka = _imgSozlesme_Arka
            };

            bool kayitBasarili = _evrakService.UpsertKursiyerEvrak(evrak);

            MessageBox.Show(
                kayitBasarili ? "Evrak bilgileri kaydedildi ✅" : "Kayıt sırasında bir sorun oluştu!",
                "Bilgi",
                MessageBoxButtons.OK,
                kayitBasarili ? MessageBoxIcon.Information : MessageBoxIcon.Error
            );
        }

        // 🔹 Tarama işlemi
        private void OpenTarama(int tip)
        {
            byte[] mevcutResim = null;

            switch (tip)
            {
                case 1: mevcutResim = _imgOgr; break;
                case 2: mevcutResim = _imgSaglik; break;
                case 3: mevcutResim = _imgSavcilik; break;
                case 4: mevcutResim = _imgImza; break;
                case 5: mevcutResim = _imgSozlesme_On; break;
                case 6: mevcutResim = _imgSozlesme_Arka; break;
            }

            using (var taramaForm = new Tarama_Sayfam(mevcutResim)) // 🔹 Mevcut resmi gönder
            {
                taramaForm.TaramaTamamlandi += (byte[] data) =>
                {
                    switch (tip)
                    {
                        case 1: _imgOgr = data; break;
                        case 2: _imgSaglik = data; break;
                        case 3: _imgSavcilik = data; break;
                        case 4: _imgImza = data; break;
                        case 5: _imgSozlesme_On = data; break;
                        case 6: _imgSozlesme_Arka = data; break;
                    }

                    LoadImageToPictureBox(data, Pic_Belgem);
                };

                taramaForm.ShowDialog();
            }
        }

        private void Btn_Tara_Ogrenim_Click(object sender, EventArgs e)
        {

        }
    }
}
